namespace UniCore.App.Models.Students;

public sealed record StudentProfile
{
    public string? BanglaName { get; init; }
    public string? Gender { get; init; }
    public string? BloodGroup { get; init; }
    public string? Nationality { get; init; }
    public string? AdmissionNumber { get; init; }
    public string? RegistrationNumber { get; init; }
    public string? RollNumber { get; init; }
    public string? Phone { get; init; }
    public string? AlternativePhone { get; init; }
    public string? PersonalEmail { get; init; }
    public string? InstitutionalEmail { get; init; }
    public string? PresentAddress { get; init; }
    public string? PermanentAddress { get; init; }
    public string? FatherName { get; init; }
    public string? FatherOccupation { get; init; }
    public string? FatherPhone { get; init; }
    public string? MotherName { get; init; }
    public string? MotherOccupation { get; init; }
    public string? MotherPhone { get; init; }
    public string? GuardianName { get; init; }
    public string? GuardianRelationship { get; init; }
    public string? GuardianPhone { get; init; }
    public string? GuardianAddress { get; init; }
    public string? Faculty { get; init; }
    public string? Department { get; init; }
    public string? Program { get; init; }
    public string? AcademicSession { get; init; }
    public string? Batch { get; init; }
    public string? Semester { get; init; }
    public string? Section { get; init; }
    public string? AdmissionType { get; init; }
    public string? StudyShift { get; init; }
    public string? Remarks { get; init; }

    public DateOnly? DateOfBirth { get; init; }

    public DateOnly? AdmissionDate { get; init; }

    public string Status { get; init; } = "Active";
}
