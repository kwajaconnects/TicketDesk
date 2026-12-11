using TicketDesk.Domain.Common;
using TicketDesk.Domain.Enums;
using TicketDesk.Domain.Exceptions;

namespace TicketDesk.Domain.Entities;

/// <summary>
/// A support request raised by a customer, tracking its lifecycle, assignment, priority, comments and audit history.
/// </summary>
public class Ticket : BaseEntity
{
    /// <summary>
    /// Short summary of the reported issue.
    /// </summary>
    public string Title { get; private set; } = string.Empty;
    /// <summary>
    /// Full description of the reported issue.
    /// </summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>
    /// Current lifecycle stage; new tickets start as Open.
    /// </summary>
    public TicketStatus Status { get; private set; } = TicketStatus.Open;
    /// <summary>
    /// Urgency assigned to the ticket.
    /// </summary>
    public TicketPriority Priority { get; private set; }
    /// <summary>
    /// UTC timestamp of the last modification, or null if the ticket has not been changed.
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }
    /// <summary>
    /// UTC timestamp of resolution, or null while the ticket is unresolved.
    /// </summary>
    public DateTime? ResolvedAt { get; private set; }

    /// <summary>
    /// Foreign key to the category this ticket belongs to.
    /// </summary>
    public Guid CategoryId { get; private set; }
    /// <summary>
    /// Navigation property to the ticket's category.
    /// </summary>
    public Category Category { get; private set; } = null!;

    /// <summary>
    /// Foreign key to the user who created the ticket.
    /// </summary>
    public Guid CreatedById { get; private set; }
    /// <summary>
    /// Navigation property to the ticket's creator.
    /// </summary>
    public User CreatedBy { get; private set; } = null!;

    /// <summary>
    /// Foreign key to the assigned agent, or null when the ticket is unassigned.
    /// </summary>
    public Guid? AssignedToId { get; private set; }
    /// <summary>
    /// Navigation property to the assigned agent, if any.
    /// </summary>
    public User? AssignedTo { get; private set; }

    // Expose read-only wrappers so callers cannot mutate the aggregate's collections directly.
    private readonly List<Comment> _comments = new();
    /// <summary>
    /// Read-only view of the comments attached to the ticket.
    /// </summary>
    public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();

    private readonly List<TicketHistory> _history = new();
    /// <summary>
    /// Read-only view of the audit records for this ticket.
    /// </summary>
    public IReadOnlyCollection<TicketHistory> History => _history.AsReadOnly();

    private Ticket() { } // for EF Core

    /// <summary>
    /// Creates a new Open ticket with validated title and description for the given category and creator.
    /// </summary>
    public Ticket(string title, string description, TicketPriority priority, Guid categoryId, Guid createdById)
    {
        Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title), 200);
        Description = Guard.AgainstNullOrWhiteSpace(description, nameof(description), 4000);
        Priority = priority;
        CategoryId = categoryId;
        CreatedById = createdById;
    }

    // ---------- Workflow ----------

    /// <summary>
    /// Assigns the ticket to an active agent, transitioning it to Assigned.
    /// </summary>
    public void Assign(User agent, Guid changedById)
    {
        if (Status is not (TicketStatus.Open or TicketStatus.Assigned))
            throw new DomainException($"A {Status} ticket cannot be assigned.");

        if (agent.role != UserRole.Agent || !agent.isActive)
            throw new DomainException("A ticket can only be assigned to an active agent.");

        ChangeStatus(TicketStatus.Assigned, changedById, $"Assigned to {agent.name}.");
        AssignedToId = agent.Id;
    }

    /// <summary>
    /// Marks an assigned ticket as Resolved and stamps the resolution time.
    /// </summary>
    public void Resolve(Guid changedById, string? note = null)
    {
        if (Status != TicketStatus.Assigned)
            throw new DomainException("Only an assigned ticket can be resolved.");

        ChangeStatus(TicketStatus.Resolved, changedById, note);
        ResolvedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Closes a resolved ticket, preventing further comments or edits.
    /// </summary>
    public void Close(Guid changedById, string? note = null)
    {
        if (Status != TicketStatus.Resolved)
            throw new DomainException("Only a resolved ticket can be closed.");

        ChangeStatus(TicketStatus.Closed, changedById, note);
    }

    /// <summary>
    /// Returns a resolved ticket to Assigned with a required reason and clears the resolution time.
    /// </summary>
    public void Reopen(Guid changedById, string reason)
    {
        if (Status != TicketStatus.Resolved)
            throw new DomainException("Only a resolved ticket can be reopened.");

        reason = Guard.AgainstNullOrWhiteSpace(reason, nameof(reason), 500);

        ChangeStatus(TicketStatus.Assigned, changedById, reason);
        ResolvedAt = null;
    }

    /// <summary>
    /// Adds a validated comment from the given author and stamps the update time; not allowed on closed tickets.
    /// </summary>
    public Comment AddComment(Guid authorId, string body)
    {
        if (Status == TicketStatus.Closed)
            throw new DomainException("Comments cannot be added to a closed ticket.");

        var comment = new Comment(authorId, body);
        _comments.Add(comment);
        UpdatedAt = DateTime.UtcNow;
        return comment;
    }

    /// <summary>
    /// Removes a comment by id and reports whether it was found; not allowed on closed tickets.
    /// </summary>
    public bool RemoveComment(Guid commentId)
    {
        if (Status == TicketStatus.Closed)
            throw new DomainException("Comments cannot be removed from a closed ticket.");

        var comment = _comments.FirstOrDefault(c => c.Id == commentId);
        if (comment == null) return false;

        // Removing a comment leaves the ticket itself (status, details and
        // timestamps) untouched.
        _comments.Remove(comment);
        return true;
    }

    // ---------- Update ----------

    /// <summary>
    /// Edits the ticket's details and records a same-status history entry; not allowed on closed tickets.
    /// </summary>
    public void Update(string title, string description, TicketPriority priority, Guid categoryId, Guid changedById)
    {
        if (Status == TicketStatus.Closed)
            throw new DomainException("A closed ticket cannot be updated.");

        Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title), 200);
        Description = Guard.AgainstNullOrWhiteSpace(description, nameof(description), 4000);
        Priority = priority;
        CategoryId = categoryId;

        // A same-status entry records a detail edit without implying a lifecycle transition.
        _history.Add(new TicketHistory(Id, changedById, Status, Status, "Ticket details updated."));
        UpdatedAt = DateTime.UtcNow;
    }

    // ---------- Internal ----------

    // Record the before/after statuses first so the audit trail stays complete once the new status is applied.
    private void ChangeStatus(TicketStatus newStatus, Guid changedById, string? note)
    {
        _history.Add(new TicketHistory(Id, changedById, Status, newStatus, note));
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }
}
