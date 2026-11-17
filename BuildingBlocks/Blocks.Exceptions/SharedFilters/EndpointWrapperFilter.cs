using Blocks.Exceptions.SharedWrappers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Blocks.Exceptions.SharedFilters;



[AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
public sealed class IgnoreWrapperAttribute : Attribute;

public class WrapperResultExecutor(OutputFormatterSelector formatterSelector,
    IHttpResponseStreamWriterFactory writerFactory,
    ILoggerFactory loggerFactory,
    IOptions<MvcOptions> mvcOptions) : ObjectResultExecutor(formatterSelector, writerFactory, loggerFactory, mvcOptions)
{
    public override Task ExecuteAsync(ActionContext context, ObjectResult result)
    {
        var endpointMetadata = context.ActionDescriptor.EndpointMetadata;
        if (endpointMetadata.Any(em => em is IgnoreWrapperAttribute))
            return base.ExecuteAsync(context, result);

        result.Value = SuccessHelper.Wrap(context.HttpContext.TraceIdentifier, result.Value);
        return base.ExecuteAsync(context, result);
    }


}

