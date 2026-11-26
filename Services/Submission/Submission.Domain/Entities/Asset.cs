namespace Submission.Domain.Entities;

public partial class Asset : IEntity
{
    public int Id { get; set; }
    public AssetName Name { get; } = null!;
    public AssetType Type { get; }

    public int ArticleId { get; set; }
    public virtual Article Article { get; set; } = null!;
    public File File { get; set; } = null!;
}
