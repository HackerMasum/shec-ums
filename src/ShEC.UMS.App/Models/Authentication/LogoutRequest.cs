namespace ShEC.UMS.App.Models.Authentication;

public sealed record LogoutRequest(
    string RefreshToken)
{
    public override string ToString() =>
        "LogoutRequest { RefreshToken = [REDACTED] }";
}
