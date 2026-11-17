using Blocks.Exceptions.Constants;
using System.Net;

namespace Blocks.Exceptions.SharedFilters;

public class UnauthorizedException : CustomException
{
    public UnauthorizedException(string details) : base(ExceptionConstants.Unauthorized + " , " + details)
    {

    }

    public UnauthorizedException() : base(ExceptionConstants.Unauthorized)
    {

    }
    public override HttpStatusCode StatusCode => HttpStatusCode.Unauthorized;
}
