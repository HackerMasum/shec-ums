namespace UniCore.Application.Authentication;

public sealed record LogoutRequest(
    string RefreshToken);