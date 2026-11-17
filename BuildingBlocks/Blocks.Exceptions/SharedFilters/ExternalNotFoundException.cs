using Blocks.Exceptions.Constants;
using System.Net;

namespace Blocks.Exceptions.SharedFilters;

public class ExternalNotFoundException(string message = ExceptionConstants.NotFoundDefault) : CustomException(message)
{
    public override HttpStatusCode StatusCode => HttpStatusCode.NotFound;
}