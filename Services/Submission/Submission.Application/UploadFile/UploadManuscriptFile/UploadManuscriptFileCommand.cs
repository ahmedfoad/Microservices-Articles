using Blocks.Core.FluentValidation;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Submission.Application.UploadFile.UploadManuscriptFile;

public record UploadManuscriptFileCommand(
    /// <summary>
    /// The asset type of the file.
    /// </summary>
    [Required]
    AssetType AssetType,

    /// <summary>
    /// The file to be uploaded
    /// </summary>
    [Required]
    IFormFile File

    ) : ArticleCommand
{
    public override ArticleActionType ActionType { get; set; } = ArticleActionType.Upload;

}


public class UploadManuscriptFileCommandValidator : ArticleCommandValidator<UploadManuscriptFileCommand>
{
    public UploadManuscriptFileCommandValidator()
    {
        RuleFor(x => x.File)
               .NotNullWithMessage(nameof(UploadManuscriptFileCommand.File));

        // Todo: validate filetype and extention

        RuleFor(x => x.AssetType).Must(IsAssetTypeAllowed)
            .WithMessage(x => $"{x.AssetType} not allowed");
     }

    private bool IsAssetTypeAllowed(AssetType assetType)
        => AllowedAssetTypes.Contains(assetType);
    public IReadOnlyCollection<AssetType> AllowedAssetTypes =>
        new HashSet<AssetType> { AssetType.Manuscript };
}
