namespace Submission.Persistence.Configurations;

public class ArticleEntityConfiguration : EntityConfiguration<Article>
{
    public override void Configure(EntityTypeBuilder<Article> builder)
    {


        builder.Property(x => x.Title)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.Scope)
            .HasMaxLength(2048)
            .IsRequired();


        builder.Property(x => x.Stage)
            .HasEnumConvertion();

        builder.Property(x => x.Type)
            .HasEnumConvertion();


        // Relations
        builder.HasOne(x => x.Journal)
            .WithMany(x => x.Articles)
            .HasForeignKey(x => x.JournalId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Assets)
            .WithOne(x => x.Article)
            .HasForeignKey(x => x.ArticleId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);


    }
}
