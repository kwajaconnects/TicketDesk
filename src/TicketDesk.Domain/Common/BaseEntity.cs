namespace TicketDesk.Domain.Common;

/// <summary>
/// Base class for persisted domain entities, supplying a generated identifier and creation timestamp.
/// </summary>
public abstract class BaseEntity
{
    // Leave the key empty: EF Core generates Guid keys client-side on Add.
    // Setting it here makes EF treat new entities as existing (UPDATE instead of INSERT).
    /// <summary>
    /// Unique identifier; left unset so EF Core generates it client-side when the entity is added.
    /// </summary>
    public Guid Id { get; protected set; }
    /// <summary>
    /// UTC timestamp recording when the entity was first created.
    /// </summary>
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
}
