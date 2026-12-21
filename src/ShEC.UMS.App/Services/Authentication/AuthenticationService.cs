using System.Net;
using ShEC.UMS.App.Services.Api;
using Microsoft.Extensions.Logging;
using ShEC.UMS.App.Models.Authentication;
using ShEC.UMS.App.Services.Storage;

namespace ShEC.UMS.App.Services.Authentication;

public sealed class AuthenticationService : IAuthenticationService
{
    private readonly IAuthenticationApi _api;
    private readonly ISessionStorage _storage;
    private readonly SessionState _state;
    private readonly ILogger<AuthenticationService> _logger;

    private readonly SemaphoreSlim _gate = new(1, 1);

    private bool _rememberMe;

    public AuthenticationService(
        IAuthenticationApi api,
        ISessionStorage storage,
        SessionState state,
        ILogger<AuthenticationService> logger)
    {
        _api = api;
        _storage = storage;
        _state = state;
        _logger = logger;
    }

    public AuthenticatedUser? CurrentUser =>
        _state.CurrentUser;

    public bool IsAuthenticated =>
        _state.IsAuthenticated;

    public event EventHandler? AuthenticationStateChanged;

    public async Task<AuthenticatedUser> LoginAsync(
        string email,
        string password,
        bool rememberMe = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        email = email.Trim();

        if (email.Length > 256 || password.Length > 1024)
        {
            throw new ArgumentException(
                "The supplied credentials are invalid.");
        }

        await _gate.WaitAsync(cancellationToken);

        AuthenticationSession? session = null;

        try
        {
            if (_state.Current is not null)
            {
                throw new InvalidOperationException(
                    "An authentication session already exists.");
            }

            await _storage.ClearAsync();

            var response = await _api.LoginAsync(
                new LoginRequest(email, password),
                cancellationToken);

            session = AuthenticationSession.FromResponse(response);

            if (rememberMe)
            {
                try
                {
                    await PersistSessionAsync(session);
                }
                catch (SessionStorageException)
                {
                    await TryRevokeSessionAsync(session);

                    throw;
                }
            }

            _rememberMe = rememberMe;
            _state.Set(session);
        }
        finally
        {
            _gate.Release();
        }

        NotifyAuthenticationStateChanged();

        return session!.User;
    }

    private static readonly TimeSpan RefreshBuffer =
        TimeSpan.FromMinutes(1);

    public async Task<string> GetAccessTokenAsync(
        CancellationToken cancellationToken = default)
    {
        var stateChanged = false;

        await _gate.WaitAsync(cancellationToken);

        try
        {
            var current = _state.Current
                ?? throw new SessionExpiredException();

            if (!current.IsRefreshTokenValid)
            {
                stateChanged = true;

                await InvalidateSessionAsync();

                throw new SessionExpiredException();
            }

            if (!current.RequiresRefresh(RefreshBuffer))
            {
                return current.AccessToken;
            }

            AuthenticationResponse response;

            try
            {
                // Once rotation begins, let the bounded HTTP request
                // complete even if the original UI request is cancelled.
                response = await _api.RefreshAsync(
                    new RefreshTokenRequest(current.RefreshToken),
                    CancellationToken.None);
            }
            catch (ApiException exception)
                when (exception.StatusCode == HttpStatusCode.Unauthorized
                    || exception.StatusCode == HttpStatusCode.Forbidden)
            {
                stateChanged = true;

                await InvalidateSessionAsync();

                throw new SessionExpiredException(exception);
            }
            catch (ApiException exception)
                when (exception.StatusCode != HttpStatusCode.TooManyRequests)
            {
                // The server may already have rotated the token.
                // Do not replay a refresh token with an uncertain outcome.
                stateChanged = true;

                await InvalidateSessionAsync();

                throw new SessionExpiredException(exception);
            }

            AuthenticationSession updated;

            try
            {
                updated = AuthenticationSession.FromResponse(response);
            }
            catch (InvalidOperationException exception)
            {
                stateChanged = true;

                await InvalidateSessionAsync();

                throw new SessionExpiredException(exception);
            }

            if (updated.User.Id != current.User.Id)
            {
                stateChanged = true;

                await InvalidateSessionAsync();

                throw new SessionExpiredException();
            }

            if (_rememberMe)
            {
                try
                {
                    await PersistSessionAsync(updated);
                }
                catch (SessionStorageException exception)
                {
                    stateChanged = true;

                    _state.Clear();
                    _rememberMe = false;

                    await TryRevokeSessionAsync(updated);

                    throw new SessionExpiredException(exception);
                }
            }

            _state.Set(updated);

            stateChanged = true;

            return updated.AccessToken;
        }
        finally
        {
            _gate.Release();

            if (stateChanged)
            {
                NotifyAuthenticationStateChanged();
            }
        }
    }

    private async Task InvalidateSessionAsync()
    {
        _state.Clear();

        _rememberMe = false;

        try
        {
            await _storage.ClearAsync();
        }
        catch (SessionStorageException)
        {
            _logger.LogWarning(
                "The invalid saved session could not be removed.");
        }
    }

    public async Task<bool> RestoreSessionAsync(
        CancellationToken cancellationToken = default)
    {
        var stateChanged = false;

        await _gate.WaitAsync(cancellationToken);

        try
        {
            if (_state.Current is not null)
            {
                return _state.Current.IsRefreshTokenValid;
            }

            var stored = await _storage.LoadAsync();

            if (stored is null)
            {
                return false;
            }

            if (!stored.IsValid)
            {
                await _storage.ClearAsync();
                return false;
            }

            cancellationToken.ThrowIfCancellationRequested();

            AuthenticationSession restored;

            try
            {
                var response = await _api.RefreshAsync(
                    new RefreshTokenRequest(stored.RefreshToken),
                    CancellationToken.None);

                restored = AuthenticationSession.FromResponse(
                    response);
            }
            catch (ApiException exception)
                when (exception.StatusCode ==
                    HttpStatusCode.TooManyRequests)
            {
                // The rate limiter rejected the request before rotation.
                // Preserve the stored session for a later attempt.
                throw;
            }
            catch (ApiException exception)
            {
                await InvalidateSessionAsync();

                if (exception.StatusCode == HttpStatusCode.Unauthorized ||
                    exception.StatusCode == HttpStatusCode.Forbidden)
                {
                    return false;
                }

                throw new SessionExpiredException(exception);
            }
            catch (InvalidOperationException exception)
            {
                await InvalidateSessionAsync();

                throw new SessionExpiredException(exception);
            }

            try
            {
                await PersistSessionAsync(restored);
            }
            catch (SessionStorageException)
            {
                await TryRevokeSessionAsync(restored);
                throw;
            }

            _rememberMe = true;

            _state.Set(restored);

            stateChanged = true;

            return true;
        }
        finally
        {
            _gate.Release();

            if (stateChanged)
            {
                NotifyAuthenticationStateChanged();
            }
        }
    }

    public async Task LogoutAsync(
        CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);

        var stateChanged = false;

        try
        {
            var current = _state.Current;

            _state.Clear();

            _rememberMe = false;

            stateChanged = true;

            Exception? storageFailure = null;
            Exception? serverFailure = null;

            try
            {
                await _storage.ClearAsync();
            }
            catch (SessionStorageException exception)
            {
                storageFailure = exception;
            }

            if (current is not null)
            {
                try
                {
                    using var timeout = new CancellationTokenSource(
                        TimeSpan.FromSeconds(30));

                    if (!current.IsAccessTokenValid &&
                        current.IsRefreshTokenValid)
                    {
                        var response = await _api.RefreshAsync(
                            new RefreshTokenRequest(
                                current.RefreshToken),
                            timeout.Token);

                        var renewed =
                            AuthenticationSession.FromResponse(response);

                        if (renewed.User.Id != current.User.Id)
                        {
                            throw new InvalidOperationException(
                                "The renewed session identity is invalid.");
                        }

                        current = renewed;
                    }

                    if (current.IsAccessTokenValid)
                    {
                        await _api.LogoutAsync(
                            current.AccessToken,
                            new LogoutRequest(current.RefreshToken),
                            timeout.Token);
                    }
                    else if (current.IsRefreshTokenValid)
                    {
                        throw new InvalidOperationException(
                            "The server session could not be revoked.");
                    }
                }
                catch (Exception exception)
                {
                    serverFailure = exception;

                    _logger.LogWarning(
                        "Server-side logout could not be confirmed.");
                }
            }

            if (storageFailure is not null)
            {
                throw new InvalidOperationException(
                    "Signed out locally, but saved session removal failed.",
                    storageFailure);
            }

            if (serverFailure is not null)
            {
                throw new InvalidOperationException(
                    "Signed out locally, but server logout could not be confirmed.",
                    serverFailure);
            }
        }
        finally
        {
            _gate.Release();

            if (stateChanged)
            {
                NotifyAuthenticationStateChanged();
            }
        }
    }

    private Task PersistSessionAsync(
        AuthenticationSession session)
    {
        return _storage.SaveAsync(
            new StoredSession(
                session.RefreshToken,
                session.RefreshTokenExpiresAtUtc));
    }

    private async Task TryRevokeSessionAsync(
        AuthenticationSession session)
    {
        using var timeout = new CancellationTokenSource(
            TimeSpan.FromSeconds(10));

        try
        {
            await _api.LogoutAsync(
                session.AccessToken,
                new LogoutRequest(session.RefreshToken),
                timeout.Token);
        }
        catch (Exception)
        {
            _logger.LogWarning(
                "The server session could not be revoked.");
        }

        try
        {
            await _storage.ClearAsync();
        }
        catch (SessionStorageException)
        {
            _logger.LogWarning(
                "The saved session could not be removed.");
        }
    }

    private void NotifyAuthenticationStateChanged()
    {
        var handlers = AuthenticationStateChanged;

        if (handlers is null)
        {
            return;
        }

        foreach (EventHandler handler in handlers.GetInvocationList())
        {
            try
            {
                handler(this, EventArgs.Empty);
            }
            catch (Exception)
            {
                _logger.LogWarning(
                    "An authentication state subscriber failed.");
            }
        }
    }
}
