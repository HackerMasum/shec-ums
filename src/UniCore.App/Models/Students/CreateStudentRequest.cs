
namespace UniCore.App.Models.Students;

public sealed record CreateStudentRequest(
    string StudentNumber,
    string FirstName,
    string LastName,
    StudentProfile? Profile = null);
