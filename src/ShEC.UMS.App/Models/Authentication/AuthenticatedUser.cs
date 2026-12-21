namespace ShEC.UMS.App.Models.Authentication;

public sealed record AuthenticatedUser(
    Guid Id,
    string Email,
    string DisplayName,
    IReadOnlyCollection<string> Roles)
{
    public bool IsInRole(string role)
    {
        return Roles.Contains(
            role,
            StringComparer.Ordinal);
    }
}
