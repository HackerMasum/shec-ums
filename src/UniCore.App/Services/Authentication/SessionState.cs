using UniCore.App.Models.Authentication;

namespace UniCore.App.Services.Authentication;

public sealed class SessionState
{
    private AuthenticationSession? _current;

    public AuthenticationSession? Current =>
        Volatile.Read(ref _current);

    public AuthenticatedUser? CurrentUser =>
        Current?.User;

    public bool IsAuthenticated =>
        Current?.IsAccessTokenValid == true;

    internal void Set(AuthenticationSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        Interlocked.Exchange(
            ref _current,
            session);
    }

    internal void Clear()
    {
        Interlocked.Exchange(
            ref _current,
            null);
    }
}
