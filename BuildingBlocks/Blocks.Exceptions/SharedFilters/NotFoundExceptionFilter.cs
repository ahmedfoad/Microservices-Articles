using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Blocks.Exceptions.SharedFilters;


public class NotFoundExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is ExternalNotFoundException ex)
        {
            context.Result = new NotFoundObjectResult(ex.Message);
            context.ExceptionHandled = true;
        }
    }
}
