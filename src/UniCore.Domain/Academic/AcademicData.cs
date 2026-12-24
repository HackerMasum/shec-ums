using System.Text.RegularExpressions;

namespace UniCore.Domain.Academic;

public sealed record AcademicData(
    string Code, string Name, string? Description = null,
    Guid? ParentId = null, int? DurationYears = null,
    int? SemesterNumber = null, decimal? Credits = null,
    string? CourseType = null, bool IsActive = true);

public interface IAcademicRecord
{
    Guid Id { get; }
    string Code { get; }
    string Name { get; }
    bool IsActive { get; }
    AcademicData ToData();
    void Update(AcademicData data);
}

public static class AcademicRules
{
    public static AcademicData Normalize(AcademicData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var code = (data.Code ?? "").Trim().ToUpperInvariant();
        var name = (data.Name ?? "").Trim();
        var description = string.IsNullOrWhiteSpace(data.Description) ? null : data.Description.Trim();
        if (!Regex.IsMatch(code, @"^[A-Z0-9][A-Z0-9_. /-]{0,29}$"))
            throw new ArgumentException("Enter a valid code (1–30 characters).");
        if (name.Length is < 2 or > 150)
            throw new ArgumentException("Name must contain 2–150 characters.");
        if (description is { Length: > 500 })
            throw new ArgumentException("Description cannot exceed 500 characters.");
        return data with { Code = code, Name = name, Description = description };
    }

    public static Guid RequireParent(Guid? parent)
        => parent is Guid id && id != Guid.Empty ? id
            : throw new ArgumentException("Select a parent academic record.");

    public static int Duration(int? value) => value is >= 1 and <= 8 ? value.Value
        : throw new ArgumentException("Duration must be 1–8 years.");

    public static int SemesterNumber(int? value) => value is >= 1 and <= 16 ? value.Value
        : throw new ArgumentException("Semester number must be 1–16.");

    public static decimal Credits(decimal? value)
    {
        if (value is not decimal credits || credits < 0.5m || credits > 12m ||
            decimal.Round(credits, 2) != credits)
            throw new ArgumentException("Credits must be 0.5–12, with at most two decimal places.");
        return credits;
    }

    public static string CourseType(string? value) => value switch
    {
        "Theory" or "Lab" or "Project" or "Other" => value,
        _ => throw new ArgumentException("Select a valid course type.")
    };
}
