using TicketDesk.Domain.Common;
using TicketDesk.Domain.Enums;

namespace TicketDesk.Domain.Entities;

/// <summary>
/// Audit record for a change to a ticket, capturing the status transition, who made it and an optional note.
/// </summary>
public class TicketHistory : BaseEntity
{
    /// <summary>
    /// Foreign key to the ticket this record belongs to.
    /// </summary>
    public Guid TicketId { get; private set; }
    /// <summary>
    /// Navigation property to the associated ticket.
    /// </summary>
    public Ticket Ticket { get; private set; } = null!;

    /// <summary>
    /// Foreign key to the user who performed the change.
    /// </summary>
    public Guid ChangedById { get; private set; }
    /// <summary>
    /// Navigation property to the user who performed the change.
    /// </summary>
    public User ChangedBy { get; private set; } = null!;

    /// <summary>
    /// Status before the change, equal to the new status for detail-only edits.
    /// </summary>
    public TicketStatus FromStatus { get; private set; }
    /// <summary>
    /// Status after the change.
    /// </summary>
    public TicketStatus ToStatus { get; private set; }
    /// <summary>
    /// Optional explanation of why the change was made.
    /// </summary>
    public string? Note { get; private set; }

    private TicketHistory() { } // for EF Core

    /// <summary>
    /// Creates a history entry for a change between two statuses.
    /// </summary>
    public TicketHistory(Guid ticketId, Guid changedById, TicketStatus fromStatus, TicketStatus toStatus, string? note = null)
    {
        TicketId = ticketId;
        ChangedById = changedById;
        FromStatus = fromStatus;
        ToStatus = toStatus;
        Note = note;
    }
}
