namespace Submission.Domain.Entities;

public partial class Article : Entity
{
    public required string Title { get; set; }
    public required string Scope { get; set; }
    public required ArticleType Type { get; set; }
    public ArticleStage Stage { get; init; }
    public int JournalId { get; init; }
    public Journal Journal { get; init; }
    public List<ArticleActor> Actors { get; set; } = [];
    private readonly List<Asset> _assets = [];
    public IReadOnlyList<Asset> Assets => _assets.AsReadOnly();

    public void AssignAuthor(Author? author, HashSet<ContributionArea> contributionAreas, object isCorrespondingAuthor)
    {
        throw new NotImplementedException();
    }
}
