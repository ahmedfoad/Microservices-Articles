namespace Submission.Persistence.Configurations;

public class AuthorActorEntityConfiguration : IEntityTypeConfiguration<ArticleActor>
{
    public void Configure(EntityTypeBuilder<ArticleActor> builder)
    {
        builder.HasKey(x => new { x.ArticleId, x.PersonId, x.Role });

        builder.HasDiscriminator(x => x.TypeDiscriminator);

        builder.Property(x => x.Role)
             .HasEnumConvertion().HasDefaultValue(UserRoleType.AUT);

        builder.HasOne(x => x.Article)
            .WithMany(x => x.Actors)
            .HasForeignKey(x => x.ArticleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Person)
            .WithMany(x => x.ArticleActors)
            .HasForeignKey(x => x.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
