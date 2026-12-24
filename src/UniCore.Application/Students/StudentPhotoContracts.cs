namespace UniCore.Application.Students;

public sealed record StudentPhotoRequest(
    byte[] ImageData,
    string ContentType);

public sealed record StudentPhotoResponse(
    Guid StudentId,
    byte[] ImageData,
    string ContentType,
    int SizeBytes,
    DateTimeOffset UpdatedAtUtc);
