using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Submission.Domain.Entities;

namespace Submission.Persistence.Configurations;

public class AuthorEntityConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {

        builder.Property(x => x.Discipline)
            .HasMaxLength(64)
            .HasComment("The Author's main field of study or research (e.g biology, computer science)");

        builder.Property(x => x.Degree)
            .HasMaxLength(64)
            .HasComment("The Author's highest academic qualifications (e.g PhD in mathematics, MSc in chemistry)");
    }
}