
namespace UniCore.App.Models.Students;

public sealed record UpdateStudentRequest(
    string StudentNumber,
    string FirstName,
    string LastName,
    StudentProfile? Profile = null);
