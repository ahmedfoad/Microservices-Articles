using Blocks.Core.Extentions;

namespace Submission.Domain.ValueObject;

public class FileExtentions
{
    public IReadOnlyList<string> Extentions { get; set; } = null!;
    public bool IsValidExtention(string extention)
        // NOTE: if the list is empty, then all extentions are allowed
        => Extentions.IsEmpty() || Extentions.Contains(extention, StringComparer.OrdinalIgnoreCase);


}
