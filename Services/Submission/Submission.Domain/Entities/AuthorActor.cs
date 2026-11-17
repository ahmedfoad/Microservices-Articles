using Articles.Abstractions.Enums;
namespace Submission.Domain.Entities;

public class AuthorActor
{
    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public UserRoleType Role { get; init; }
    public string TypeDiscriminator { get; init; } = null!;
    public ICollection<ContributionArea> ContributionAreas { get; init; }
}


