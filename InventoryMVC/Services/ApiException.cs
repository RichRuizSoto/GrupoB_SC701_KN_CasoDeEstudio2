using System.Net;

namespace InventoryMVC.Services;

public sealed class ApiException : Exception
{
    public ApiException(string message, HttpStatusCode statusCode)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public HttpStatusCode StatusCode { get; }
}
