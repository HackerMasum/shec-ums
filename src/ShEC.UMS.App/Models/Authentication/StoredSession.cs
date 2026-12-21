namespace ShEC.UMS.App.Models.Authentication;

public sealed record StoredSession(
    string RefreshToken,
    DateTimeOffset ExpiresAtUtc)
{
    public bool IsValid =>
        !string.IsNullOrWhiteSpace(RefreshToken) &&
        ExpiresAtUtc > DateTimeOffset.UtcNow;

    public override string ToString() =>
        "StoredSession { RefreshToken = [REDACTED] }";
}
