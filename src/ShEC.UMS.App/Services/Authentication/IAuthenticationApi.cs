using ShEC.UMS.App.Models.Authentication;

namespace ShEC.UMS.App.Services.Authentication;

public interface IAuthenticationApi
{
    Task<AuthenticationResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);

    Task<AuthenticationResponse> RefreshAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default);

    Task<AuthenticatedUser> GetCurrentUserAsync(
        string accessToken,
        CancellationToken cancellationToken = default);

    Task LogoutAsync(
        string accessToken,
        LogoutRequest request,
        CancellationToken cancellationToken = default);
}
