using UniCore.App.Models.Dashboard;

namespace UniCore.App.Services.Dashboard;

public interface IDashboardApi
{
    Task<DashboardSummary> GetSummaryAsync(
        CancellationToken cancellationToken = default);

    Task<HealthResponse> GetApiHealthAsync(
        CancellationToken cancellationToken = default);

    Task<HealthResponse> GetDatabaseHealthAsync(
        CancellationToken cancellationToken = default);
}
