namespace UniCore.Application.Students;

public sealed record UpdateStudentRequest(
    string StudentNumber,
    string FirstName,
    string LastName);
