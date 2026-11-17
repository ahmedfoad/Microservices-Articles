using System.Net;

namespace Blocks.Exceptions;

public abstract class CustomException(string message, Exception? exception = null) : Exception(message, exception)
{
    public virtual HttpStatusCode StatusCode => HttpStatusCode.BadRequest;
}