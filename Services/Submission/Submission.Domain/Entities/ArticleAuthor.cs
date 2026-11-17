using Articles.Abstractions.Enums;

namespace Submission.Domain.Entities;

public class ArticleAuthor : AuthorActor
{
    public HashSet<ContributionArea> ContributionAreas { get; init; } = null!; 
}


