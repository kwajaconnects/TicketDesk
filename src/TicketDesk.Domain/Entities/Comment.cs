using TicketDesk.Domain.Common;

namespace TicketDesk.Domain.Entities;

// A comment is part of a ticket's data, not an independently managed resource.
// It is created and removed through the Ticket aggregate; the owner relationship
// and its foreign key are handled by EF Core as an owned collection.
/// <summary>
/// A message authored by a user on a ticket, managed as part of the ticket aggregate.
/// </summary>
public class Comment : BaseEntity
{
    /// <summary>
    /// Foreign key to the user who wrote the comment.
    /// </summary>
    public Guid AuthorId { get; private set; }
    /// <summary>
    /// Navigation property to the comment's author.
    /// </summary>
    public User Author { get; private set; } = null!;

    /// <summary>
    /// Validated text content of the comment.
    /// </summary>
    public string Body { get; private set; } = string.Empty;

    private Comment() { } // for EF Core

    /// <summary>
    /// Creates a comment with validated body text from the given author.
    /// </summary>
    public Comment(Guid authorId, string body)
    {
        AuthorId = authorId;
        Body = Guard.AgainstNullOrWhiteSpace(body, nameof(body), 2000);
    }
}
