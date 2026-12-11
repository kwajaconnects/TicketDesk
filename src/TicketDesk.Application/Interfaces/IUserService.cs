using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Interfaces;

/// <summary>
/// User account queries plus administrative and self-service updates.
/// </summary>
public interface IUserService
{
    /// <summary>Lists all user accounts.</summary>
    Task<List<UserDto>> GetAllAsync();

    /// <summary>Filters users by a role name such as Customer, Agent or Admin.</summary>
    Task<List<UserDto>> GetByRoleAsync(string role);

    /// <summary>Lists active agents available for ticket assignment.</summary>
    Task<List<UserDto>> GetAgentsAsync();

    /// <summary>Looks up one user, or returns null when the id is unknown.</summary>
    Task<UserDto?> GetByIdAsync(Guid id);

    /// <summary>Administrative update of a user's name, email, role and active flag.</summary>
    Task<UserDto?> UpdateAsync(Guid id, UpdateUserRequest request);

    /// <summary>Self-service update restricted to the user's own name, email and password.</summary>
    Task<UserDto?> UpdateProfileAsync(Guid id, UpdateProfileRequest request);

    /// <summary>Deactivates a user so their historical tickets and comments are preserved.</summary>
    Task<bool> DeleteAsync(Guid id);
}
