namespace ShEC.UMS.App.Services.Storage;

public sealed class SessionStorageException : Exception
{
    public SessionStorageException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}
