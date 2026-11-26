using Articles.Abstractions.Enums;
using Blocks.Exceptions.SharedFilters;

namespace Submission.Domain.Entities;

public partial class Article
{
    public void AssignAuthor(Author author, HashSet<ContributionArea> contributionAreas, bool isCorrespondingAuthor)
    {
        var role = isCorrespondingAuthor ? UserRoleType.CORAUT : UserRoleType.AUT;

        if (Actors.Exists(a => a.PersonId == author.Id && a.Role == role))
            throw new DomainException($"Autor {author.Email} is already assigned to the article");

        Actors.Add(new()
        {
            ContributionAreas = contributionAreas,
            Person = author,
            Role = role
        });

        // Todo : Create domain event
    }

    public Asset CreateAsset(AssetTypeDefinition type)
    {
        var maxAssetNumber = _assets
        .Where(a=>a.Type == type.Id)
    }
}
