internal class ArticleAuthorEntityConfiguration : IEntityTypeConfiguration<ArticleAuthor>
{
    public void Configure(EntityTypeBuilder<ArticleAuthor> builder)
    {
        builder.Property(x => x.ContributionAreas)
            .HasJsonCollectionConversion()
            .IsRequired();
    }
}
