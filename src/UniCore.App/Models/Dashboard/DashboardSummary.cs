namespace UniCore.App.Models.Dashboard;

public sealed record DashboardSummary(
    int TotalStudents,
    int? TotalDepartments,
    int? TotalCourses,
    int? TotalUsers,
    DateTimeOffset GeneratedAtUtc);
