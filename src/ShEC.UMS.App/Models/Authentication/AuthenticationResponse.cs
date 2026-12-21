namespace ShEC.UMS.App.Models.Authentication;

public sealed record AuthenticationResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    DateTimeOffset RefreshTokenExpiresAtUtc,
    AuthenticatedUser User)
{
    public override string ToString() =>
        "AuthenticationResponse { Tokens = [REDACTED] }";
}
