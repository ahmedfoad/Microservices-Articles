using Submission.Domain.Entities.ValueObject;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Submission.Domain.Entities;

public partial class Author
{
    public static Author Create(
                string email,
                string firstName,
                string lastName,
                string title,
                string affiliation
                )
    {
        var author = new Author
        {
            Email = EmailAddress.Create(email),
            FirstName = firstName,
            LastName = lastName,
            Title = title,
            Affiliation = affiliation
        };

        // todo - Add AuthorCreated domain event
        return author;
    }
}


