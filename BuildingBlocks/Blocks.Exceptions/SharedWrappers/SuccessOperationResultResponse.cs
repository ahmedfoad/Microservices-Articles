namespace Blocks.Exceptions.SharedWrappers;

public class SuccessOperationResultResponse<T> : OperationResultResponse<T>
{
    public SuccessOperationResultResponse(string traceId, T Result)
    {
        TraceId = traceId;
        Status = true;
        this.Data = Result;
    }
}