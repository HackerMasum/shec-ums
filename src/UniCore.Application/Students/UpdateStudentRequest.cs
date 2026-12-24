using UniCore.Domain.Students;

namespace UniCore.Application.Students;

public sealed record UpdateStudentRequest(
    string StudentNumber,
    string FirstName,
    string LastName,
    StudentProfile? Profile = null);
