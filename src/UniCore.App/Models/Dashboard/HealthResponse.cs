namespace UniCore.App.Models.Dashboard;

public sealed record HealthResponse(
    string Status,
    string? Database = null)
{
    public bool IsHealthy =>
        string.Equals(
            Status,
            "Healthy",
            StringComparison.OrdinalIgnoreCase);
}
