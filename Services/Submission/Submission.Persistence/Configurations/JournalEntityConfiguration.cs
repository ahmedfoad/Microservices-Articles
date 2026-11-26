namespace Submission.Persistence.Configurations
{
    public class JournalEntityConfiguration : EntityConfiguration<Journal>
    {
        public override void Configure(EntityTypeBuilder<Journal> builder)
        {
            builder.Property(x => x.Name)
                .HasMaxLength(64)
                .IsRequired();

            builder.Property(x => x.Abreviation)
                .HasMaxLength(8)
                .IsRequired();
        }
    }
}
