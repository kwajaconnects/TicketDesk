namespace TicketDesk.Domain.Enums;

/// <summary>
/// Roles that determine a user's permissions within the system.
/// </summary>
public enum UserRole
{
    /// <summary>
    /// End user who submits and views their own tickets.
    /// </summary>
    Customer = 1,
    /// <summary>
    /// Support staff member who handles assigned tickets.
    /// </summary>
    Agent = 2,
    /// <summary>
    /// Administrator with full management privileges.
    /// </summary>
    Admin = 3
}