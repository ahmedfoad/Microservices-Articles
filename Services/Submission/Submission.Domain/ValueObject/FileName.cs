namespace Submission.Domain.ValueObject;

public class FileName : StringValueObject
{

    private FileName(string value) => Value = value;

    public static FileName Create(Asset asset, FileExtention extention)
    {
        var assetName = asset.Name.Value;

        return new($"{assetName}.{extention}");
    }

}
