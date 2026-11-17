using System.Text.Json.Serialization;

namespace Blocks.Exceptions.SharedWrappers;

public class OperationResult<T>
{
    public OperationResultResponse<T>? Response { get; set; }
}
public class OperationResultResponse<T>
{
    public bool Status { get; set; }
    public string ResponseCode { get; set; } = "0";
    [JsonPropertyName("responseDesc")]
    public string ResponseDescription { get; set; } = "0";
    [JsonPropertyName("data")]
    public T? Data { get; set; }
    [JsonPropertyName("requestUUID")]
    public string? TraceId { get; set; }
    [JsonPropertyName("traceError")]
    public string? ErrorMessage { get; set; }
    [JsonPropertyName("traceErrorStacktrace")]
    public string? ErrorStacktrace { get; set; }
    public List<string>? Errors { get; set; }
}