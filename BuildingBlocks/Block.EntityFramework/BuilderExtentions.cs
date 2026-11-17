using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace Blocks.EntityFramework;

public static class BuilderExtentions
{
    public static PropertyBuilder<TEnum> HasEnumConvertion<TEnum>(this PropertyBuilder<TEnum> builder) where TEnum : Enum
    {
        return builder.HasConversion(
              x => x.ToString(),
              x => (TEnum)Enum.Parse(typeof(TEnum), x));
    }

    public static PropertyBuilder<T> HasJsonCollectionConversion<T>(this PropertyBuilder<T> builder)
    {
        return builder.HasConversion(BuilderJsonListConvertor<T>());
    }

    public static ValueConverter<TCollection, string> BuilderJsonListConvertor<TCollection>()
    {
        Func<TCollection, string> serializeFunc = v => JsonSerializer.Serialize(v);
        Func<string, TCollection> deserializeFunc = v => JsonSerializer.Deserialize<TCollection>(v ?? "[]");

        return new ValueConverter<TCollection, string>
            (
                v => serializeFunc(v),
                v => deserializeFunc(v)
            );

    }
}
