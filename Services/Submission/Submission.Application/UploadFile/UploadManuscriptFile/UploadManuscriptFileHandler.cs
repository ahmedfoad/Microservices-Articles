namespace Submission.Application.UploadFile.UploadManuscriptFile;

public class UploadManuscriptFileHandler
    (
    Repository<Article, SubmissionDbContext> articleRepository,
    Repository<AssetTypeDefinition, SubmissionDbContext> assetTypeDefinitionRepository
    ) : IRequestHandler<UploadManuscriptFileCommand, IdResponse>
{
    public async Task<IdResponse> Handle(UploadManuscriptFileCommand command, CancellationToken ct)
    {
        var article = await articleRepository.GetByIdOrThrowAsync(command.ArticleId);
        var assetType = await assetTypeDefinitionRepository.FindByIdAsync((int)command.AssetType);
        Asset asset = null;
        if (!assetType.AllowMutipleAssets)
            asset = article.Assets.SingleOrDefault(x => x.Type == assetType.Id);


        if (asset is null)
            asset = article.CreateAsset();


        await articleRepository.SaveChangesAsync(ct);

        return new IdResponse(article.Id);
    }

    private async Task AssignCurrenUserAsAuthor(Article article, UploadManuscriptFileCommand command)
    {
        var author = await articleRepository.Context.Authors.SingleOrDefaultAsync(x => x.UserId == command.CreatedById);
        if (author is not null)
        {
        }
    }
}
