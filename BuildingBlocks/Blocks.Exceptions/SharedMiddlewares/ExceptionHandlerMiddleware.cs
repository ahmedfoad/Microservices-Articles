using Blocks.Exceptions.SharedFilters;
using Blocks.Exceptions.SharedWrappers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Mime;
using System.Text.Json;

namespace Blocks.Exceptions.SharedMiddlewares;

public static class ExceptionHandlerMiddleware
{
    public static void UseGlobalExceptionHandler(this WebApplication app)
    {
        app.UseExceptionHandler(appError =>
        {
            appError.Run(async context =>
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = MediaTypeNames.Application.Json;

                var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                if (contextFeature != null)
                {
                    var response = new FailedOperationResultResponse<object>(
                        context.TraceIdentifier,
                        ExceptionMessages.InternalServerError,
                        contextFeature.Error.StackTrace ?? "");

                    if (contextFeature.Error != null)
                    {
                        Console.WriteLine($"Exception type: {contextFeature.Error.GetType().FullName}");
                        Console.WriteLine($"Is CustomException: {contextFeature.Error is CustomException}");

                        if (contextFeature.Error.InnerException != null)
                        {
                            Console.WriteLine($"Inner exception type: {contextFeature.Error.InnerException.GetType().FullName}");
                            Console.WriteLine($"Inner is CustomException: {contextFeature.Error.InnerException is CustomException}");
                        }
                    }

                    if (contextFeature.Error is FluentValidation.ValidationException validationException)
                    {
                        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        response = new FailedOperationResultResponse<object>(
                            context.TraceIdentifier,
                            ExceptionMessages.BadRequest,
                            validationException.Errors
                                .Select(error => $"{error.PropertyName}: {error.ErrorMessage}")
                                .Distinct()
                                .ToList());
                    }
                    else if (contextFeature.Error is CustomException customException)
                    {
                        context.Response.StatusCode = (int)customException.StatusCode;
                        var exception = contextFeature.Error;

                        response = exception switch
                        {
                            ExternalBadRequestException badRequestException => new FailedOperationResultResponse<object>(
                                context.TraceIdentifier,
                                ExceptionMessages.BadRequest,
                                badRequestException.ValidationErrors?.ToList() ?? []),

                            ExternalNotFoundException => new FailedOperationResultResponse<object>(
                                context.TraceIdentifier,
                                ExceptionMessages.NotFound),

                            NotFoundException notFoundException => new FailedOperationResultResponse<object>(
                                context.TraceIdentifier,
                                notFoundException.Message,
                                []),

                            BadRequestException badRequestException => new FailedOperationResultResponse<object>(
                                context.TraceIdentifier,
                                ExceptionMessages.BadRequest,
                                badRequestException.StackTrace ?? "",
                                ValidationErrorFormatter.FormatValidationErrors(badRequestException.ValidationErrors)),

                            InfrastructureException infrastructureException => new FailedOperationResultResponse<object>(
                                context.TraceIdentifier,
                                ExceptionMessages.Infrastructure,
                                infrastructureException.StackTrace ?? "",
                                []),

                            UnauthorizedException unauthorizedException => new FailedOperationResultResponse<object>(
                                context.TraceIdentifier,
                                ExceptionMessages.Unauthorized + "\n" +
                                unauthorizedException.InnerException?.Message,
                                unauthorizedException.StackTrace ?? "",
                                []),

                            ForbiddenException forbiddenException => new FailedOperationResultResponse<object>(
                                context.TraceIdentifier,
                                ExceptionMessages.Forbidden,
                                forbiddenException.StackTrace ?? "",
                                []),

                            _ => new FailedOperationResultResponse<object>(
                                context.TraceIdentifier,
                                exception.Message,
                                exception.StackTrace ?? "")
                        };
                    }

                    await context.Response.WriteAsync(JsonSerializer.Serialize(response));
                }
            });
        });
    }
}

internal static class ExceptionMessages
{
    public const string InternalServerError = "An unexpected error occurred.";
    public const string BadRequest = "The request was invalid.";
    public const string NotFound = "The requested resource was not found.";
    public const string Unauthorized = "You are not authorized to access this resource.";
    public const string Forbidden = "You do not have permission to perform this action.";
    public const string Infrastructure = "A system error occurred. Please try again later.";
}

internal static class ValidationErrorFormatter
{
    public static List<string> FormatValidationErrors(Dictionary<string, string[]>? validationErrors)
    {
        if (validationErrors is null || validationErrors.Count == 0)
        {
            return [];
        }

        return validationErrors
            .SelectMany(entry => entry.Value.Select(message => $"{entry.Key}: {message}"))
            .ToList();
    }
}
