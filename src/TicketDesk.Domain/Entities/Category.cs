using TicketDesk.Domain.Common;

namespace TicketDesk.Domain.Entities;

/// <summary>
/// A classification used to group tickets; can be deactivated to prevent further use.
/// </summary>
public class Category : BaseEntity
{
    /// <summary>
    /// Display name of the category.
    /// </summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>
    /// Optional explanation of what the category covers.
    /// </summary>
    public string? Description { get; private set; }
    /// <summary>
    /// Whether the category is available for new tickets.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    private Category() { } // for EF Core

    /// <summary>
    /// Creates a category with a validated name and optional description.
    /// </summary>
    public Category(string name, string? description = null)
    {
        Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name), 100);
        Description = description;
    }

    /// <summary>
    /// Replaces the category's name and description.
    /// </summary>
    public void Update(string name, string? description)
    {
        Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name), 100);
        Description = description;
    }

    /// <summary>
    /// Activates or deactivates the category.
    /// </summary>
    public void SetActive(bool active) => IsActive = active;
}
