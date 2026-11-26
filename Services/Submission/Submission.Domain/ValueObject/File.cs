namespace Submission.Domain.ValueObject;

public class File
{
    public required string OriginalName { get; init; } = default!;
    public required string FileServerId { get; init; } = default!;
    public required long Size { get; init; } = default!;
    public required FileName Name { get; init; } = default!;
    public required FileExtention Extention { get; init; } = default!;

}
