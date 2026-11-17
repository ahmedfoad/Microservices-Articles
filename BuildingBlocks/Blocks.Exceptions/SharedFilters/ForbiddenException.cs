using Blocks.Exceptions.Constants;
using System.Net;


namespace Blocks.Exceptions.SharedFilters;

public class ForbiddenException() : CustomException(ExceptionConstants.Forbidden)
{
    public override HttpStatusCode StatusCode => HttpStatusCode.Forbidden;
}