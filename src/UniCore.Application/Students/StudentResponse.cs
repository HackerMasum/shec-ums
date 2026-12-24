using UniCore.Domain.Students;

namespace UniCore.Application.Students;

public sealed record StudentResponse(
    Guid Id,
    string StudentNumber,
    string FirstName,
    string LastName,
    string FullName,
    StudentProfile? Profile = null,
    DateTimeOffset? CreatedAtUtc = null,
    DateTimeOffset? UpdatedAtUtc = null);
