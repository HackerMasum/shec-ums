namespace UniCore.Application.Students;

public sealed record CreateStudentRequest(
    string StudentNumber,
    string FirstName,
    string LastName);
