using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace ShEC.UMS.App.Services.Api;

public sealed class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<T> GetAsync<T>(
        string endpoint,
        string? accessToken = null,
        CancellationToken cancellationToken = default)
    {
        return SendAsync<T>(
            HttpMethod.Get,
            endpoint,
            null,
            accessToken,
            cancellationToken);
    }

    public Task<T> PostAsync<T>(
        string endpoint,
        object request,
        string? accessToken = null,
        CancellationToken cancellationToken = default)
    {
        return SendAsync<T>(
            HttpMethod.Post,
            endpoint,
            request,
            accessToken,
            cancellationToken);
    }

    public Task<T> PutAsync<T>(
        string endpoint,
        object request,
        string? accessToken = null,
        CancellationToken cancellationToken = default)
    {
        return SendAsync<T>(
            HttpMethod.Put,
            endpoint,
            request,
            accessToken,
            cancellationToken);
    }

    public async Task DeleteAsync(
        string endpoint,
        string? accessToken = null,
        CancellationToken cancellationToken = default)
    {
        using var response = await SendRequestAsync(
            HttpMethod.Delete,
            endpoint,
            null,
            accessToken,
            cancellationToken);
    }

    public async Task PostAsync(
        string endpoint,
        object request,
        string? accessToken = null,
        CancellationToken cancellationToken = default)
    {
        using var response = await SendRequestAsync(
            HttpMethod.Post,
            endpoint,
            request,
            accessToken,
            cancellationToken);
    }

    private async Task<T> SendAsync<T>(
        HttpMethod method,
        string endpoint,
        object? body,
        string? accessToken,
        CancellationToken cancellationToken)
    {
        using var response = await SendRequestAsync(
            method,
            endpoint,
            body,
            accessToken,
            cancellationToken);

        try
        {
            var result = await response.Content.ReadFromJsonAsync<T>(
                JsonOptions,
                cancellationToken);

            return result ?? throw new ApiException(
                "The server returned an empty response.");
        }
        catch (JsonException exception)
        {
            throw new ApiException(
                "The server returned an invalid response.",
                response.StatusCode,
                exception);
        }
    }

    private async Task<HttpResponseMessage> SendRequestAsync(
        HttpMethod method,
        string endpoint,
        object? body,
        string? accessToken,
        CancellationToken cancellationToken)
    {
        var uri = ResolveEndpoint(endpoint);

        using var request = new HttpRequestMessage(method, uri);

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    accessToken);
        }

        if (body is not null)
        {
            request.Content = JsonContent.Create(
                body,
                options: JsonOptions);
        }

        HttpResponseMessage response;

        try
        {
            response = await _httpClient.SendAsync(
                request,
                cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            throw new ApiException(
                "Unable to connect to the server.",
                innerException: exception);
        }
        catch (OperationCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            throw new ApiException(
                "The server took too long to respond.",
                innerException: exception);
        }

        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        var statusCode = response.StatusCode;
        response.Dispose();

        throw new ApiException(
            GetErrorMessage(statusCode),
            statusCode);
    }

    private Uri ResolveEndpoint(string endpoint)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);

        var baseAddress = _httpClient.BaseAddress
            ?? throw new InvalidOperationException(
                "The API base address is not configured.");

        if (!Uri.TryCreate(
                baseAddress,
                endpoint,
                out var target))
        {
            throw new ArgumentException(
                "Invalid API endpoint.",
                nameof(endpoint));
        }

        if (!string.Equals(
                target.Scheme,
                baseAddress.Scheme,
                StringComparison.OrdinalIgnoreCase)
            || !string.Equals(
                target.Host,
                baseAddress.Host,
                StringComparison.OrdinalIgnoreCase)
            || target.Port != baseAddress.Port
            || !string.IsNullOrEmpty(target.UserInfo))
        {
            throw new InvalidOperationException(
                "Requests outside the configured API are not allowed.");
        }

        return target;
    }

    private static string GetErrorMessage(
        HttpStatusCode statusCode)
    {
        return statusCode switch
        {
            HttpStatusCode.BadRequest =>
                "Please check the information you entered.",

            HttpStatusCode.Unauthorized =>
                "Authentication failed or your session has expired.",

            HttpStatusCode.Forbidden =>
                "You do not have permission to perform this action.",

            HttpStatusCode.NotFound =>
                "The requested resource was not found.",

            HttpStatusCode.Conflict =>
                "The information conflicts with an existing record.",

            HttpStatusCode.TooManyRequests =>
                "Too many requests. Please try again later.",

            HttpStatusCode.ServiceUnavailable =>
                "The server is temporarily unavailable.",

            _ when (int)statusCode >= 500 =>
                "A server error occurred. Please try again later.",

            _ =>
                "The request could not be completed."
        };
    }
}
