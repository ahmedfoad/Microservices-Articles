using Blocks.Core.FluentValidation;

namespace Submission.Application.Features.AssignAuthor;

public record AssignAuthorCommand(int AuthorId, bool isCorrespondingAuthor, HashSet<ContributionArea> ContributionAreas)
    : ArticleCommand
{
    public override ArticleActionType ActionType { get; set; } = ArticleActionType.AssignAuthor;
}

public class AssignAuthorCommandValidatior : ArticleCommandValidator<AssignAuthorCommand>
{
    public AssignAuthorCommandValidatior()
    {
        RuleFor(x => x.AuthorId).GreaterThan(0).WithMessageForInvalidId(nameof(AssignAuthorCommand.AuthorId));
        RuleFor(x => x.ContributionAreas)
            .NotEmptyWithMessage(nameof(AssignAuthorCommand.ContributionAreas));
    }
}
