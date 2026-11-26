using Blocks.Core.Constraints;
using Blocks.Core.FluentValidation;
using Submission.Domain.Entities.ValueObject;

namespace Submission.Application.Features.CreateAndAssignAuthor;

public record CreateAndAssignAuthorCommand(
    int? UserId,
    string? FirstName,
    string? LastName,
    string? Title,
    string? Email,
    string? Affiliation,
    HashSet<ContributionArea> ContributionAreas,
    bool IsCorrespondingAuthor = false
    ) : ArticleCommand
{
    public override ArticleActionType ActionType { get; set; } = ArticleActionType.AssignAuthor;
   
}


public class CreateAndAssignAuthorCommandValidator : ArticleCommandValidator<CreateAndAssignAuthorCommand>
{
    public CreateAndAssignAuthorCommandValidator()
    {
        When(x => x.UserId == null, () =>
        {
            RuleFor(x => x.Email)
             .NotEmptyWithMessage(nameof(CreateAndAssignAuthorCommand.Email))
             .MaximumLengthWithMessage(MaxLength.C64, nameof(CreateAndAssignAuthorCommand.Email));

            RuleFor(x => x.FirstName)
               .NotEmptyWithMessage(nameof(CreateAndAssignAuthorCommand.FirstName))
               .MaximumLengthWithMessage(MaxLength.C64, nameof(CreateAndAssignAuthorCommand.FirstName));

            RuleFor(x => x.LastName)
               .NotEmptyWithMessage(nameof(CreateAndAssignAuthorCommand.LastName))
               .MaximumLengthWithMessage(MaxLength.C256, nameof(CreateAndAssignAuthorCommand.LastName));

            RuleFor(x => x.Title)
               .NotEmptyWithMessage(nameof(CreateAndAssignAuthorCommand.Title))
               .MaximumLengthWithMessage(MaxLength.C32, nameof(CreateAndAssignAuthorCommand.Title));

            RuleFor(x => x.Affiliation)
               .NotEmptyWithMessage(nameof(CreateAndAssignAuthorCommand.Affiliation))
               .MaximumLengthWithMessage(MaxLength.C512, nameof(CreateAndAssignAuthorCommand.Affiliation));
        });

        RuleFor(x => x.ContributionAreas)
               .NotEmptyWithMessage(nameof(CreateAndAssignAuthorCommand.ContributionAreas));
    }
}
