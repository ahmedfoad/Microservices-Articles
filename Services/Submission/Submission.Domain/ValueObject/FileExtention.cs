namespace Submission.Domain.ValueObject;

public class FileExtention : StringValueObject
{

    private FileExtention(string value) => Value = value;

    public static FileExtention FromFileName(string fileName, AssetTypeDefinition assetType)
    {
        var extention = Path.GetExtension(fileName)[1..]; // remove the '.' using Range operator [1..]
        Guard.ThrowIfNullOrWhiteSpace(extention);

        //validate extension against AssetType

        Guard.ThrowIfNotEqual(
            assetType.AllowFileExtentions.IsValidExtention(extention), true);


        return new FileExtention(extention);
    }


}