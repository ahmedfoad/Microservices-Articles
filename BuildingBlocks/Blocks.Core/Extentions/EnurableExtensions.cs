namespace Blocks.Core.Extentions;

public static class EnurableExtensions
{
    public static bool IsEmpty<T>(this IEnumerable<T> enuerable)
        => !enuerable.Any();
}
