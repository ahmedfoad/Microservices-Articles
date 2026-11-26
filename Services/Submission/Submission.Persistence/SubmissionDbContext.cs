namespace Submission.Persistence;

public class SubmissionDbContext(DbContextOptions<SubmissionDbContext> options) : DbContext(options)
{
    #region Entities
    public DbSet<Article> Articles { get; set; }
    public DbSet<Journal> Journals { get; set; }

    public DbSet<Person> People { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<ArticleActor> ArticleActors { get; set; }
    public DbSet<Asset> Assets { get; set; }
    public DbSet<AssetTypeDefinition> AssetTypes { get; set; }
    //public DbSet<ArticleAuthor> ArticleAuthors { get; set; }
    //public DbSet<AuthorActor> AuthorActors { get; set; }



    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
    }
}
