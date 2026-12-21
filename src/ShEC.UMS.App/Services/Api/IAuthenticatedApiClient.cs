namespace ShEC.UMS.App.Services.Api;

public interface IAuthenticatedApiClient
{
    Task<T> GetAsync<T>(
        string endpoint,
        CancellationToken cancellationToken = default);

    Task<T> PostAsync<T>(
        string endpoint,
        object request,
        CancellationToken cancellationToken = default);

    Task<T> PutAsync<T>(
        string endpoint,
        object request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string endpoint,
        CancellationToken cancellationToken = default);
}
