namespace TicketDesk.Domain.Enums;

/// <summary>
/// Urgency levels used to rank tickets.
/// </summary>
public enum TicketPriority
{
    /// <summary>
    /// Minor issue with little impact.
    /// </summary>
    Low = 1,
    /// <summary>
    /// Standard priority issue.
    /// </summary>
    Medium = 2,
    /// <summary>
    /// Important issue needing prompt attention.
    /// </summary>
    High = 3,
    /// <summary>
    /// Urgent issue requiring immediate attention.
    /// </summary>
    Critical = 4
}