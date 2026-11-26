namespace Submission.Application.Features.CreateAndAssignAuthor;

internal class CreateAndAssignAuthorHandler(Repository<Article, SubmissionDbContext> articleRepository) : IRequestHandler<CreateAndAssignAuthorCommand, IdResponse>
{
    public async Task<IdResponse> Handle(CreateAndAssignAuthorCommand command, CancellationToken ct)
    {
        var article = await articleRepository.GetByIdOrThrowAsync(command.ArticleId);

        Author? author = null;
        if (command.UserId is null) // Author is not an user
             // author = Command.Adapt<Author>();
            author = Author.Create(
                command.Email!,
                command.FirstName!,
                command.LastName!,
                command.Title!,
                command.Affiliation!
                );
        else { } // Todo: Autor is an user

        article.AssignAuthor(author,command.ContributionAreas,command.IsCorrespondingAuthor);

        await articleRepository.SaveChangesAsync(ct);

        return new IdResponse(article.Id);
    }

    private async Task AssignCurrenUserAsAuthor(Article article, CreateAndAssignAuthorCommand command)
    {
        var author = await articleRepository.Context.Authors.SingleOrDefaultAsync(x => x.UserId == command.CreatedById);
        if (author is not null)
        {
        }
    }
}
