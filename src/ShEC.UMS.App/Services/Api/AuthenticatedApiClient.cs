using ShEC.UMS.App.Services.Authentication;

namespace ShEC.UMS.App.Services.Api;

public sealed class AuthenticatedApiClient(
    IApiClient api,
    IAuthenticationService authentication)
    : IAuthenticatedApiClient
{
    public async Task<T> GetAsync<T>(
        string endpoint,
        CancellationToken cancellationToken = default)
    {
        var token = await authentication.GetAccessTokenAsync(
            cancellationToken);

        return await api.GetAsync<T>(
            endpoint,
            token,
            cancellationToken);
    }

    public async Task<T> PostAsync<T>(
        string endpoint,
        object request,
        CancellationToken cancellationToken = default)
    {
        var token = await authentication.GetAccessTokenAsync(
            cancellationToken);

        return await api.PostAsync<T>(
            endpoint,
            request,
            token,
            cancellationToken);
    }

    public async Task<T> PutAsync<T>(
        string endpoint,
        object request,
        CancellationToken cancellationToken = default)
    {
        var token = await authentication.GetAccessTokenAsync(
            cancellationToken);

        return await api.PutAsync<T>(
            endpoint,
            request,
            token,
            cancellationToken);
    }

    public async Task DeleteAsync(
        string endpoint,
        CancellationToken cancellationToken = default)
    {
        var token = await authentication.GetAccessTokenAsync(
            cancellationToken);

        await api.DeleteAsync(
            endpoint,
            token,
            cancellationToken);
    }
}
