namespace Submission.Persistence.Configurations;

internal class AssetEntityConfiguration : EntityConfiguration<Asset>
{
    public override void Configure(EntityTypeBuilder<Asset> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.Type)
            .HasEnumConvertion();

        builder.ComplexProperty(
            x => x.Name, builder =>
            {
                builder.Property(b => b.Value)
                // if we didn't add this line, EF will generate a random name
                .HasColumnName(builder.Metadata.PropertyInfo!.Name)
                .HasMaxLength(MaxLength.C64)
                .IsRequired();
            });

        builder.ComplexProperty(
            x => x.File, fileBuilder =>
            {
                new FileEntityConfiguration().Configure(fileBuilder);
            });




    }
}

