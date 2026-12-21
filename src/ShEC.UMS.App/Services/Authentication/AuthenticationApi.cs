using ShEC.UMS.App.Models.Authentication;
using ShEC.UMS.App.Services.Api;

namespace ShEC.UMS.App.Services.Authentication;

public sealed class AuthenticationApi(
    IApiClient apiClient) : IAuthenticationApi
{
    private const string BaseEndpoint = "api/auth";

    public Task<AuthenticationResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        return apiClient.PostAsync<AuthenticationResponse>(
            $"{BaseEndpoint}/login",
            request,
            cancellationToken: cancellationToken);
    }

    public Task<AuthenticationResponse> RefreshAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        return apiClient.PostAsync<AuthenticationResponse>(
            $"{BaseEndpoint}/refresh",
            request,
            cancellationToken: cancellationToken);
    }

    public Task<AuthenticatedUser> GetCurrentUserAsync(
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<AuthenticatedUser>(
            $"{BaseEndpoint}/me",
            accessToken,
            cancellationToken);
    }

    public Task LogoutAsync(
        string accessToken,
        LogoutRequest request,
        CancellationToken cancellationToken = default)
    {
        return apiClient.PostAsync(
            $"{BaseEndpoint}/logout",
            request,
            accessToken,
            cancellationToken);
    }
}
