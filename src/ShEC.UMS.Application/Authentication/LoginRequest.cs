namespace ShEC.UMS.Application.Authentication;

public sealed record LoginRequest(
    string Email,
    string Password);