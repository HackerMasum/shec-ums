namespace ShEC.UMS.Application.Authentication;

public sealed record LogoutRequest(
    string RefreshToken);