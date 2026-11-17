using Blocks.EntityFramework.EntityConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Submission.Domain.Entities;

namespace Submission.Persistence.Configurations;

public class PersonEntityConfiguration : EntityConfiguration<Person>
{
    public override void Configure(EntityTypeBuilder<Person> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.FirstName)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.LastName)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.Title)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.Affiliation)
            .HasMaxLength(512)
            .HasComment("Institution or organization they are associated with when they conduct thier research")
            .IsRequired();

        builder.HasDiscriminator(x => x.TypeDiscrimintor)
            .HasValue<Person>(nameof(Person)) // base class
            .HasValue<Author>(nameof(Author)); // inhireted class
            

        builder.Property(x => x.TypeDiscrimintor)
          .IsRequired(false);

        // Index
        builder.HasIndex(x => x.UserId)
            .IsUnique();

        builder.ComplexProperty(x => x.Email, emailBuilder =>
        {
            emailBuilder.Property(email => email.Value)
                .HasColumnName(nameof(Person.Email))
                .HasMaxLength(254);
        });
    }
}

