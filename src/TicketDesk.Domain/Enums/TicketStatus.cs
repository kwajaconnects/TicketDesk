namespace TicketDesk.Domain.Enums;

/// <summary>
/// Lifecycle states a ticket moves through from creation to closure.
/// </summary>
public enum TicketStatus
{
    /// <summary>
    /// Newly created ticket awaiting assignment.
    /// </summary>
    Open = 1,
    /// <summary>
    /// Ticket claimed by an agent and in progress.
    /// </summary>
    Assigned = 2,
    /// <summary>
    /// Ticket whose issue has been addressed, awaiting closure or reopen.
    /// </summary>
    Resolved = 3,
    /// <summary>
    /// Finalized ticket that can no longer be modified.
    /// </summary>
    Closed = 4
}