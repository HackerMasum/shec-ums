namespace ShEC.UMS.App.Models.Authentication;

public sealed record AuthenticationSession(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    DateTimeOffset RefreshTokenExpiresAtUtc,
    AuthenticatedUser User)
{
    public bool IsAccessTokenValid =>
        !string.IsNullOrWhiteSpace(AccessToken) &&
        AccessTokenExpiresAtUtc > DateTimeOffset.UtcNow;

    public bool IsRefreshTokenValid =>
        !string.IsNullOrWhiteSpace(RefreshToken) &&
        RefreshTokenExpiresAtUtc > DateTimeOffset.UtcNow;

    public bool RequiresRefresh(TimeSpan buffer)
    {
        return string.IsNullOrWhiteSpace(AccessToken) ||
               AccessTokenExpiresAtUtc <=
               DateTimeOffset.UtcNow.Add(buffer);
    }

    public static AuthenticationSession FromResponse(
        AuthenticationResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        if (string.IsNullOrWhiteSpace(response.AccessToken) ||
            string.IsNullOrWhiteSpace(response.RefreshToken) ||
            response.AccessTokenExpiresAtUtc <= DateTimeOffset.UtcNow ||
            response.RefreshTokenExpiresAtUtc <= DateTimeOffset.UtcNow ||
            response.User is null ||
            response.User.Id == Guid.Empty ||
            response.User.Roles is null)
        {
            throw new InvalidOperationException(
                "The server returned an invalid authentication session.");
        }

        return new AuthenticationSession(
            response.AccessToken,
            response.RefreshToken,
            response.AccessTokenExpiresAtUtc,
            response.RefreshTokenExpiresAtUtc,
            response.User);
    }

    public override string ToString() =>
        "AuthenticationSession { Tokens = [REDACTED] }";
}
