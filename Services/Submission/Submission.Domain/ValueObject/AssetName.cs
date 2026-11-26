namespace Submission.Domain.ValueObject;

public class AssetName : StringValueObject
{
    private AssetName(string value) => Value = value;

    public static AssetName FromAssetType(AssetTypeDefinition assetType)
     => new(assetType.Name.ToString());

}
