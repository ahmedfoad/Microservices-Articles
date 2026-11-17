using Articles.Abstractions;
using Blocks.EntityFramework;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Submission.Domain.Entities;
using Submission.Persistence;

namespace Submission.Application.Features.CreateArticle;

internal class CreateArticleCommandHandler(Repository<Journal, SubmissionDbContext> journalRepository) : IRequestHandler<CreateArticleCommand, IdResponse>
{
    public async Task<IdResponse> Handle(CreateArticleCommand command, CancellationToken ct)
    {
        var journal = await journalRepository.FindByIdOrThrowAsync(command.JournalId);
        // todo implement notfoundexception

        var article = journal.CreateArticle(command.Title, command.ArticleType, command.Scope);

        await AssignCurrenUserAsAuthor(article, command);
        
        await journalRepository.SaveChangesAsync(ct);

        return new IdResponse(article.Id);
    }

    private async Task AssignCurrenUserAsAuthor(Article article, CreateArticleCommand command)
    {
        var author = await journalRepository.Context.Authors.SingleOrDefaultAsync(x => x.UserId == command.CreatedById);
        if (author is not null)
        { 
             }
    }
}
