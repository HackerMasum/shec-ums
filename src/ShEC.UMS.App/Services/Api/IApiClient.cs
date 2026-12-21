namespace ShEC.UMS.App.Services.Api;

public interface IApiClient
{
    Task<T> GetAsync<T>(
        string endpoint,
        string? accessToken = null,
        CancellationToken cancellationToken = default);

    Task<T> PostAsync<T>(
        string endpoint,
        object request,
        string? accessToken = null,
        CancellationToken cancellationToken = default);

    Task<T> PutAsync<T>(
        string endpoint,
        object request,
        string? accessToken = null,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string endpoint,
        string? accessToken = null,
        CancellationToken cancellationToken = default);

    Task PostAsync(
        string endpoint,
        object request,
        string? accessToken = null,
        CancellationToken cancellationToken = default);
}
