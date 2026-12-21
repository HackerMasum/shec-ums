using System.Text.Json;
using Microsoft.Maui.Storage;
using ShEC.UMS.App.Configuration;
using ShEC.UMS.App.Models.Authentication;

namespace ShEC.UMS.App.Services.Storage;

public sealed class SecureSessionStorage : ISessionStorage
{
    private readonly ISecureStorage _secureStorage;
    private readonly string _storageKey;

    private readonly SemaphoreSlim _gate = new(1, 1);

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public SecureSessionStorage(
        ISecureStorage secureStorage,
        AppSettings settings)
    {
        _secureStorage = secureStorage;

        var address = settings.ApiBaseAddress.AbsoluteUri;

        var hash = System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(address));

        _storageKey =
            $"shec.ums.session.v1.{Convert.ToHexString(hash)}";
    }

    public async Task SaveAsync(StoredSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        if (!session.IsValid)
        {
            throw new ArgumentException(
                "Cannot store an expired or invalid session.",
                nameof(session));
        }

        await _gate.WaitAsync();

        try
        {
            var json = JsonSerializer.Serialize(
                session,
                JsonOptions);

            await _secureStorage.SetAsync(
                _storageKey,
                json);
        }
        catch (Exception exception)
        {
            throw new SessionStorageException(
                "Unable to securely save the session.",
                exception);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<StoredSession?> LoadAsync()
    {
        await _gate.WaitAsync();

        try
        {
            var json = await _secureStorage.GetAsync(
                _storageKey);

            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            StoredSession? session;

            try
            {
                session = JsonSerializer.Deserialize<StoredSession>(
                    json,
                    JsonOptions);
            }
            catch (JsonException)
            {
                _secureStorage.Remove(_storageKey);
                return null;
            }

            if (session is null || !session.IsValid)
            {
                _secureStorage.Remove(_storageKey);
                return null;
            }

            return session;
        }
        catch (Exception exception)
        {
            throw new SessionStorageException(
                "Unable to restore the saved session.",
                exception);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task ClearAsync()
    {
        await _gate.WaitAsync();

        try
        {
            _secureStorage.Remove(_storageKey);

            if (await _secureStorage.GetAsync(_storageKey) is not null)
            {
                throw new InvalidOperationException(
                    "The saved session could not be removed.");
            }
        }
        catch (Exception exception)
        {
            throw new SessionStorageException(
                "Unable to remove the saved session.",
                exception);
        }
        finally
        {
            _gate.Release();
        }
    }
}
