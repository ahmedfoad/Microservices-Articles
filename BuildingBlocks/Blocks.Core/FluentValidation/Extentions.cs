using Blocks.Core.Extentions;
using FluentValidation;


namespace Blocks.Core.FluentValidation;

public static class Extentions
{
    public static IRuleBuilderOptions<T, TProperty> WithMessageForInvalidId<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, string propertyName)
        => rule.WithMessage(x => ValidationMessages.InvalidId.FormatWith(propertyName));
    public static IRuleBuilderOptions<T, TProperty> NotEmptyWithMessage<T, TProperty>(this IRuleBuilder<T, TProperty> rule, string propertyName)
        => rule.NotEmpty()
               .WithMessage(x => ValidationMessages.NullOrEmptyValue.FormatWith(propertyName));

    public static IRuleBuilderOptions<T, TProperty> NotNullWithMessage<T, TProperty>(this IRuleBuilder<T, TProperty> rule, string propertyName)
      => rule.NotNull()
             .WithMessage(x => ValidationMessages.NullOrEmptyValue.FormatWith(propertyName));


    public static IRuleBuilderOptions<T, string?> MaximumLengthWithMessage<T>(this IRuleBuilder<T, string?> rule, int maxLength, string propertyName)
        => rule.MaximumLength(maxLength)
               .WithMessage(x => ValidationMessages.MaxLenghtExceeded.FormatWith(propertyName, maxLength));
}

