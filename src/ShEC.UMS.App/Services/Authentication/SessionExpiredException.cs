namespace ShEC.UMS.App.Services.Authentication;

public sealed class SessionExpiredException : Exception
{
    public SessionExpiredException(
        Exception? innerException = null)
        : base(
            "Your session has expired. Please sign in again.",
            innerException)
    {
    }
}
