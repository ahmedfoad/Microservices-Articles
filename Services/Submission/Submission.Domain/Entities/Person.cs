using Blocks.Domain.Entities;
using Submission.Domain.Entities.ValueObject;

namespace Submission.Domain.Entities;

public class Person : IEntity
{
    public int Id { get; set; }
    public int? UserId { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string FullName => $"{FirstName} {LastName}";
    public string? Title { get; init; }
    public EmailAddress? Email { get; init; }
    public string? Affiliation { get; init; }
    public string TypeDiscrimintor { get; init; } = null!; // EF Discrimintor
    public IReadOnlyList<AuthorActor> ArticleActors { get; init; } = [];
}
