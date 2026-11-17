namespace Blocks.Exceptions.SharedWrappers;

public class FailedOperationResultResponse<T> : OperationResultResponse<T>
{
    public FailedOperationResultResponse(string traceId, string errorMessage)
    {
        TraceId = traceId;
        Status = false;
        ErrorMessage = errorMessage;
        Errors = new List<string>();
    }

    public FailedOperationResultResponse(string traceId, string errorMessage, string errorStacktrace)
    {
        TraceId = traceId;
        Status = false;
        ErrorMessage = errorMessage;
        ErrorStacktrace = errorStacktrace;
        Errors = new List<string>();
    }

    public FailedOperationResultResponse(string traceId, string errorMessage, string errorStacktrace, List<string> errors)
    {
        TraceId = traceId;
        Status = false;
        ErrorMessage = errorMessage;
        ErrorStacktrace = errorStacktrace;
        Errors = errors;
    }

    public FailedOperationResultResponse(string responseCode, string traceId, string errorMessage, string errorStacktrace, List<string> errors)
    {
        ResponseCode = responseCode;
        TraceId = traceId;
        Status = false;
        ErrorMessage = errorMessage;
        ErrorStacktrace = errorStacktrace;
        Errors = errors;
    }


    public FailedOperationResultResponse(string traceId, string errorMessage, List<string> errors)
    {
        TraceId = traceId;
        Status = false;
        ErrorMessage = errorMessage;
        Errors = errors;
    }
}
