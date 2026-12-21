namespace ShEC.UMS.App.Models.Authentication;

public sealed record RefreshTokenRequest(
    string RefreshToken)
{
    public override string ToString() =>
        "RefreshTokenRequest { RefreshToken = [REDACTED] }";
}
