using Microsoft.EntityFrameworkCore;
using UniCore.Application.Dashboard;

namespace UniCore.Infrastructure.Persistence.Queries;

public sealed class DashboardQueryService(
    UniCoreDbContext db) : IDashboardQueryService
{
    public async Task<DashboardSummary> GetSummaryAsync(
        bool includeUserCount,
        CancellationToken cancellationToken = default)
    {
        var totalStudents = await db.Students
            .CountAsync(cancellationToken);

        int? totalUsers = null;

        if (includeUserCount)
        {
            totalUsers = await db.Users
                .CountAsync(cancellationToken);
        }

        return new DashboardSummary(
            TotalStudents: totalStudents,
            TotalDepartments: await db.Set<UniCore.Domain.Academic.Department>().CountAsync(cancellationToken),
            TotalCourses: await db.Set<UniCore.Domain.Academic.Course>().CountAsync(cancellationToken),
            TotalUsers: totalUsers,
            GeneratedAtUtc: DateTimeOffset.UtcNow);
    }
}
