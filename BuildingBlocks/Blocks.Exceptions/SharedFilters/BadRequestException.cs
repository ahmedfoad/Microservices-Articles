namespace Blocks.Exceptions.SharedFilters;

public class BadRequestException(string message, Exception? exception = null) : CustomException(message, exception)
{
    public Dictionary<string, string[]>? ValidationErrors { get; set; }
}
