namespace ShEC.UMS.App.Models.Authentication;

public sealed record LoginRequest(
    string Email,
    string Password)
{
    public override string ToString() =>
        "LoginRequest { Credentials = [REDACTED] }";
}
