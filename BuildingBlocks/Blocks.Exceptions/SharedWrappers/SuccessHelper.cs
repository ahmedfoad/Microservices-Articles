namespace Blocks.Exceptions.SharedWrappers;

public static class SuccessHelper
{
    public static OperationResult<T> Wrap<T>(string traceId, T result)
    {
        return new OperationResult<T>
        {
            Response = new SuccessOperationResultResponse<T>(traceId, result),
        };
    }
}