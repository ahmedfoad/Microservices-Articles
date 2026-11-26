namespace Submission.Domain.Entities;

public class AssetTypeDefinition : EnumEntity<AssetType>
{
    public byte MaxFileSizeInMB { get; init; }
    public int MaxFileSizeInBytes => (MaxFileSizeInMB * 1024 * 1024);
    public string DefaultFileExtention { get; init; }
    public FileExtentions AllowFileExtentions { get; init; }

    public int MaxAssetCount { get; init; } // limit max files for upload
    public bool AllowMutipleAssets => MaxAssetCount > 1;
}
