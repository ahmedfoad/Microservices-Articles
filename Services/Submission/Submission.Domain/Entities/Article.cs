using Articles.Abstractions.Enums;
using Blocks.Domain.Entities;

namespace Submission.Domain.Entities;

public partial class Article : IEntity
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Scope { get; set; }
    public required ArticleType Type { get; set; }
    public ArticleStage Stage { get; init; }
    public int JournalId { get; init; }
    public Journal Journal { get; init; }
    public List<AuthorActor> Actors { get; set; } = [];
}
