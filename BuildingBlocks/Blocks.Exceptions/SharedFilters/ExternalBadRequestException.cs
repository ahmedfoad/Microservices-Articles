using FluentValidation.Results;


namespace Blocks.Exceptions.SharedFilters;

public class ExternalBadRequestException : CustomException
{
    public List<string>? ValidationErrors { get; set; }
    public ExternalBadRequestException(string message, ValidationResult validationResult, Exception? exception = null) : base(message, exception)
        => ValidationErrors = [.. validationResult.Errors.Select(ve => $"{ve.PropertyName}:{ve.ErrorMessage}")];
    public ExternalBadRequestException(string message, Exception? exception = null) : base(message, exception)
        => ValidationErrors = [message];
}