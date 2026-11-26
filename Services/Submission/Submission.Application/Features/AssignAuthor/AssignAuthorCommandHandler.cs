namespace Submission.Application.Features.AssignAuthor;

public class AssignAuthorCommandHandler(AssignAuthorCommand command, ArticleRepository articleRepository)
    : IRequestHandler<AssignAuthorCommand, IdResponse>
{
    public async Task<IdResponse> Handle(AssignAuthorCommand request, CancellationToken cancellationToken)
    {
        var article = await articleRepository.GetByIdOrThrowAsync(command.ArticleId);
        var author = await articleRepository.Context.Authors.FindByIdOrThrowAsync(command.AuthorId);

        article.AssignAuthor(author, command.ContributionAreas, command.IsCorrespondingAuthor);

        await articleRepository.SaveChangesAsync();

        return new(article.Id);
    }
}
