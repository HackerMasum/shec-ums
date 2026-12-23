using System.Net.Http.Json;
using UniCore.App.Models.Dashboard;
using UniCore.App.Services.Api;

namespace UniCore.App.Services.Dashboard;

public sealed class DashboardApi(
    IAuthenticatedApiClient authenticatedClient,
    HttpClient httpClient) : IDashboardApi
{
    public async Task<DashboardSummary> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        var summary = await authenticatedClient
            .GetAsync<DashboardSummary>(
                "api/dashboard/summary",
                cancellationToken);

        return summary ?? throw new InvalidOperationException(
            "The dashboard response was empty.");
    }

    public Task<HealthResponse> GetApiHealthAsync(
        CancellationToken cancellationToken = default)
    {
        return GetHealthAsync(
            "health",
            cancellationToken);
    }

    public Task<HealthResponse> GetDatabaseHealthAsync(
        CancellationToken cancellationToken = default)
    {
        return GetHealthAsync(
            "health/database",
            cancellationToken);
    }

    private async Task<HealthResponse> GetHealthAsync(
        string endpoint,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(
            endpoint,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return new HealthResponse("Unavailable");
        }

        var health = await response.Content
            .ReadFromJsonAsync<HealthResponse>(
                cancellationToken: cancellationToken);

        return health ?? new HealthResponse("Unknown");
    }
}
