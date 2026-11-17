using System.Net;

namespace Blocks.Exceptions.SharedFilters;

public class InfrastructureException(string message) : CustomException(message)
{
    public override HttpStatusCode StatusCode => HttpStatusCode.InternalServerError;
}