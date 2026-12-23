namespace UniCore.Application.Dashboard;

public interface IDashboardQueryService
{
    Task<DashboardSummary> GetSummaryAsync(
        bool includeUserCount,
        CancellationToken cancellationToken = default);
}
