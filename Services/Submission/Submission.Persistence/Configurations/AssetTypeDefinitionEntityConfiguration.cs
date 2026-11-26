namespace Submission.Persistence.Configurations;

internal class AssetTypeDefinitionEntityConfiguration : IEntityTypeConfiguration<AssetTypeDefinition>
{
    public void Configure(EntityTypeBuilder<AssetTypeDefinition> builder)
    {
        builder.HasIndex(e => e.Name).IsUnique();

        builder.Property(x => x.Name)
               .HasEnumConvertion()
               .HasMaxLength(MaxLength.C64)
               .IsRequired()
               .HasColumnOrder(1);

        builder.Property(x => x.DefaultFileExtention)
            .HasMaxLength(MaxLength.C8)
            .HasDefaultValue("pdf")
            .IsRequired();


        builder.ComplexProperty(x => x.AllowFileExtentions,
            builder =>
            {
                var converter = BuilderExtentions.BuilderJsonListConvertor<string>();
                builder.Property(x => x.Extentions)
                        .HasConversion(converter)
                        .HasColumnName(builder.Metadata.PropertyInfo!.Name)
                        .IsRequired();
            });


    }
}

