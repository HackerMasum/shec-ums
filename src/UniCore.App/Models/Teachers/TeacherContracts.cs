namespace UniCore.App.Models.Teachers;

public sealed record TeacherData(
    string EmployeeNumber, string FullName, Guid DepartmentId,
    string Designation, string EmploymentType, string Status, DateOnly JoiningDate,
    string? Gender = null, string? Email = null, string? Phone = null,
    string? Qualification = null, string? Specialization = null,
    string? OfficeRoom = null, string? Address = null, string? Notes = null);

public sealed record TeacherResponse(Guid Id, TeacherData Data, string DepartmentCode,
    string DepartmentName, int AssignedCourseCount, DateTimeOffset CreatedAtUtc, DateTimeOffset UpdatedAtUtc);
public sealed record TeacherAssignmentRequest(Guid CourseId);
public sealed record TeacherAssignmentResponse(Guid Id, Guid TeacherId, Guid CourseId,
    string CourseCode, string CourseName, decimal Credits, string CourseType, bool CourseIsActive, DateTimeOffset AssignedAtUtc);
