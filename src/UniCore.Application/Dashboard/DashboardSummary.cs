namespace UniCore.Application.Dashboard;

public sealed record DashboardSummary(
    int TotalStudents,
    int? TotalDepartments,
    int? TotalCourses,
    int? TotalUsers,
    DateTimeOffset GeneratedAtUtc);
