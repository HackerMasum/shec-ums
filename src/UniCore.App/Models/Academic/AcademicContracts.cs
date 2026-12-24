namespace UniCore.App.Models.Academic;

public sealed record AcademicData(
    string Code, string Name, string? Description = null,
    Guid? ParentId = null, int? DurationYears = null,
    int? SemesterNumber = null, decimal? Credits = null,
    string? CourseType = null, bool IsActive = true);

public sealed record AcademicResponse(Guid Id, AcademicData Data);
