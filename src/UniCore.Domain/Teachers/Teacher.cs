using System.Net.Mail;
using System.Text.RegularExpressions;

namespace UniCore.Domain.Teachers;

public sealed record TeacherData(
    string EmployeeNumber, string FullName, Guid DepartmentId,
    string Designation, string EmploymentType, string Status, DateOnly JoiningDate,
    string? Gender = null, string? Email = null, string? Phone = null,
    string? Qualification = null, string? Specialization = null,
    string? OfficeRoom = null, string? Address = null, string? Notes = null);

public sealed class Teacher
{
    private Teacher() { }

    public Teacher(TeacherData data)
    {
        Id = Guid.NewGuid();
        CreatedAtUtc = DateTimeOffset.UtcNow;
        Update(data);
    }

    public Guid Id { get; private set; }
    public string EmployeeNumber { get; private set; } = "";
    public string FullName { get; private set; } = "";
    public Guid DepartmentId { get; private set; }
    public string Designation { get; private set; } = "";
    public string EmploymentType { get; private set; } = "";
    public string Status { get; private set; } = "";
    public DateOnly JoiningDate { get; private set; }
    public string? Gender { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Qualification { get; private set; }
    public string? Specialization { get; private set; }
    public string? OfficeRoom { get; private set; }
    public string? Address { get; private set; }
    public string? Notes { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public TeacherData ToData() => new(EmployeeNumber, FullName, DepartmentId,
        Designation, EmploymentType, Status, JoiningDate, Gender, Email, Phone,
        Qualification, Specialization, OfficeRoom, Address, Notes);

    public void Update(TeacherData data)
    {
        // Validate all fields before changing the entity.
        data = TeacherRules.Normalize(data);
        EmployeeNumber = data.EmployeeNumber;
        FullName = data.FullName;
        DepartmentId = data.DepartmentId;
        Designation = data.Designation;
        EmploymentType = data.EmploymentType;
        Status = data.Status;
        JoiningDate = data.JoiningDate;
        Gender = data.Gender;
        Email = data.Email;
        Phone = data.Phone;
        Qualification = data.Qualification;
        Specialization = data.Specialization;
        OfficeRoom = data.OfficeRoom;
        Address = data.Address;
        Notes = data.Notes;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }
}

public static class TeacherRules
{
    public static TeacherData Normalize(TeacherData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var employee = (data.EmployeeNumber ?? "").Trim().ToUpperInvariant();
        var name = string.Join(' ', (data.FullName ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        var designation = (data.Designation ?? "").Trim();
        var email = Optional(data.Email, 160, "Email")?.ToLowerInvariant();
        var phone = Optional(data.Phone, 20, "Phone");
        var gender = Optional(data.Gender, 20, "Gender");

        if (!Regex.IsMatch(employee, @"^[A-Z0-9][A-Z0-9/_.-]{0,29}$"))
            throw new ArgumentException("Employee number must contain 1–30 letters, digits, slash, dot, hyphen or underscore.");
        if (name.Length is < 2 or > 120 || !Regex.IsMatch(name, @"^[\p{L}\p{M}][\p{L}\p{M} .'-]*$"))
            throw new ArgumentException("Enter a valid teacher name (2–120 characters).");
        if (data.DepartmentId == Guid.Empty)
            throw new ArgumentException("Select a department.");
        if (designation.Length is < 2 or > 80)
            throw new ArgumentException("Designation must contain 2–80 characters.");
        if (data.EmploymentType is not ("Full-time" or "Part-time" or "Visiting" or "Contract"))
            throw new ArgumentException("Select a valid employment type.");
        if (data.Status is not ("Active" or "On leave" or "Inactive"))
            throw new ArgumentException("Select a valid teacher status.");
        if (data.JoiningDate < new DateOnly(1950, 1, 1) || data.JoiningDate > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Joining date must be between 1950 and today.");
        if (gender is not null && gender is not ("Male" or "Female" or "Other" or "Prefer not to say"))
            throw new ArgumentException("Select a valid gender.");
        if (email is not null && (!MailAddress.TryCreate(email, out var parsed) ||
            !string.Equals(parsed.Address, email, StringComparison.OrdinalIgnoreCase) ||
            !parsed.Host.Contains('.')))
            throw new ArgumentException("Enter a valid email address.");
        if (phone is not null && !Regex.IsMatch(phone, @"^\+?[0-9]{7,15}$"))
            throw new ArgumentException("Phone must contain 7–15 digits, with an optional leading +.");

        return data with
        {
            EmployeeNumber = employee, FullName = name, Designation = designation, Gender = gender,
            Email = email, Phone = phone,
            Qualification = Optional(data.Qualification, 160, "Qualification"),
            Specialization = Optional(data.Specialization, 160, "Specialization"),
            OfficeRoom = Optional(data.OfficeRoom, 50, "Office room"),
            Address = Optional(data.Address, 400, "Address"),
            Notes = Optional(data.Notes, 500, "Notes")
        };
    }

    private static string? Optional(string? value, int max, string field)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        value = value.Trim();
        if (value.Length > max) throw new ArgumentException($"{field} cannot exceed {max} characters.");
        return value;
    }
}

public sealed class TeacherCourseAssignment
{
    private TeacherCourseAssignment() { }

    public TeacherCourseAssignment(Guid teacherId, Guid courseId)
    {
        if (teacherId == Guid.Empty || courseId == Guid.Empty)
            throw new ArgumentException("Select a teacher and course.");
        Id = Guid.NewGuid();
        TeacherId = teacherId;
        CourseId = courseId;
        AssignedAtUtc = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TeacherId { get; private set; }
    public Guid CourseId { get; private set; }
    public DateTimeOffset AssignedAtUtc { get; private set; }
}
