public class FileEntityConfiguration
{
    public void Configure(ComplexPropertyBuilder<File> builder)
    {
        builder.Property(x => x.OriginalName)
            .HasMaxLength(MaxLength.C256)
            .HasComment("Original full file name, with extention");

        builder.Property(x => x.FileServerId)
            .HasMaxLength(MaxLength.C64);

        builder.Property(x => x.Size)
            .HasComment("Size of the file in kilobytes");

        builder.ComplexProperty(
            x => x.Extention, complextBuilder =>
                complextBuilder.Property(y => y.Value)
                    .HasColumnName($"{builder.Metadata.ClrType.Name}_{complextBuilder.Metadata.PropertyInfo!.Name}")
                    .HasMaxLength(MaxLength.C8)
            );

        builder.ComplexProperty(
            x => x.Name, complextBuilder =>
                complextBuilder.Property(y => y.Value)
                    .HasColumnName($"{builder.Metadata.ClrType.Name}_{complextBuilder.Metadata.PropertyInfo!.Name}")
                    .HasMaxLength(MaxLength.C64)
                    .HasComment("Final name of the file after renaming")
            );

    }
}
