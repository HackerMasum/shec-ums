namespace ShEC.UMS.Application.Authentication;

public static class SystemRoles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Admin = "Admin";
    public const string Principal = "Principal";
    public const string DepartmentHead = "DepartmentHead";
    public const string Teacher = "Teacher";
    public const string Student = "Student";
    public const string AccountsOfficer = "AccountsOfficer";
    public const string OfficeStaff = "OfficeStaff";

    public static IReadOnlyList<string> All { get; } =
        Array.AsReadOnly(new[]
        {
            SuperAdmin,
            Admin,
            Principal,
            DepartmentHead,
            Teacher,
            Student,
            AccountsOfficer,
            OfficeStaff
        });
}