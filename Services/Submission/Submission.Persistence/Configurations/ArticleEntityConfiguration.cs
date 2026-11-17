using Blocks.EntityFramework;
using Blocks.EntityFramework.EntityConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Submission.Domain.Entities;

namespace Submission.Persistence.Configurations
{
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



        }
    }
}
