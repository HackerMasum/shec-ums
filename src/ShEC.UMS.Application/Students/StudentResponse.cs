namespace ShEC.UMS.Application.Students;

public sealed record StudentResponse(
    Guid Id,
    string StudentNumber,
    string FirstName,
    string LastName,
    string FullName);
