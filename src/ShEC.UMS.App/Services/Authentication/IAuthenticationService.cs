using ShEC.UMS.App.Models.Authentication;

namespace ShEC.UMS.App.Services.Authentication;

public interface IAuthenticationService
{
    AuthenticatedUser? CurrentUser { get; }

    bool IsAuthenticated { get; }

    event EventHandler? AuthenticationStateChanged;

    Task<bool> RestoreSessionAsync(
        CancellationToken cancellationToken = default);

    Task LogoutAsync(
        CancellationToken cancellationToken = default);

    Task<string> GetAccessTokenAsync(
        CancellationToken cancellationToken = default);

    Task<AuthenticatedUser> LoginAsync(
        string email,
        string password,
        bool rememberMe = false,
        CancellationToken cancellationToken = default);
}
