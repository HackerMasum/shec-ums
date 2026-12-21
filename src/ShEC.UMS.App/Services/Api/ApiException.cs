using System.Net;

namespace ShEC.UMS.App.Services.Api;

public sealed class ApiException : Exception
{
    public HttpStatusCode? StatusCode { get; }

    public ApiException(
        string message,
        HttpStatusCode? statusCode = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }
}
