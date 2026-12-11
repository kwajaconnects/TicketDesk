using TicketDesk.Domain.Common;
using TicketDesk.Domain.Enums;

namespace TicketDesk.Domain.Entities;

/// <summary>
/// A registered account that can own tickets and comments, with credentials and a role that governs permissions.
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// Display name of the user.
    /// </summary>
    public string name { get; private set; } = string.Empty;
    /// <summary>
    /// Lower-case login email address, normalized so lookups are case-insensitive.
    /// </summary>
    public string email { get; private set; } = string.Empty;
    /// <summary>
    /// Stored password hash; the plain-text password is never retained.
    /// </summary>
    public string passwordHash { get; private set; } = string.Empty;
    /// <summary>
    /// Permission level assigned to the user.
    /// </summary>
    public UserRole role { get; private set; }
    /// <summary>
    /// Whether the account is enabled for login and ticket assignment.
    /// </summary>
    public bool isActive { get; private set; } = true;

    private User() { } // for EF Core

    /// <summary>
    /// Creates a new active user with validated name and email and the supplied role.
    /// </summary>
    public User(string name, string email, string passwordHash, UserRole role)
    {
        this.name = Guard.AgainstNullOrWhiteSpace(name, nameof(name), 200);
        // Normalize email to a canonical form so comparisons and lookups are case-insensitive.
        this.email = Guard.AgainstNullOrWhiteSpace(email, nameof(email), 200).ToLowerInvariant();
        this.passwordHash = passwordHash;
        this.role = role;
    }

    /// <summary>
    /// Replaces the user's name, email, role and active state in one administrative operation.
    /// </summary>
    public void Update(string name, string email, UserRole role, bool isActive)
    {
        this.name = Guard.AgainstNullOrWhiteSpace(name, nameof(name), 200);
        this.email = Guard.AgainstNullOrWhiteSpace(email, nameof(email), 200).ToLowerInvariant();
        this.role = role;
        this.isActive = isActive;
    }

    // Self-service: a user may change their own name and email, never their role or active state.
    /// <summary>
    /// Updates only the user's own name and email, leaving role and active state unchanged.
    /// </summary>
    public void UpdateProfile(string name, string email)
    {
        this.name = Guard.AgainstNullOrWhiteSpace(name, nameof(name), 200);
        this.email = Guard.AgainstNullOrWhiteSpace(email, nameof(email), 200).ToLowerInvariant();
    }

    /// <summary>
    /// Enables or disables the account.
    /// </summary>
    public void SetActive(bool active) => isActive = active;

    /// <summary>
    /// Replaces the stored password hash.
    /// </summary>
    public void ChangePassword(string passwordHash) => this.passwordHash = passwordHash;
}
