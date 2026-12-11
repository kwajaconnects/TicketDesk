namespace TicketDesk.Application.DTOs;

/// <summary>Credentials supplied when creating a new user account.</summary>
/// <param name="name">Display name for the new account.</param>
/// <param name="email">Login identifier, normalized to lowercase before storage.</param>
/// <param name="password">Plain-text password that is hashed before persistence.</param>
/// <param name="role">Requested role; an empty or unknown value falls back to Customer.</param>
public record RegisterRequest(string name, string email, string password, string role);

/// <summary>Credentials submitted for authentication.</summary>
/// <param name="email">Registered email address.</param>
/// <param name="password">Plain-text password checked against the stored hash.</param>
public record LoginRequest(string email, string password);

/// <summary>Sign-in result carrying a signed token and the authenticated user's identity.</summary>
/// <param name="token">JWT to present on subsequent requests.</param>
public record AuthResponse(string token, string email, string name, string role);

/// <summary>User view returned by queries and update operations.</summary>
/// <param name="role">Role name as a string, ready for display or authorization checks.</param>
/// <param name="isActive">False for deactivated users, whose historical records are retained.</param>
public record UserDto(Guid id, string name, string email, string role, bool isActive);

/// <summary>Administrative update of a user's profile, role and activation state.</summary>
/// <param name="isActive">Set false to deactivate the account instead of deleting its history.</param>
public record UpdateUserRequest(string name, string email, string role, bool isActive);

// Self-service profile update. All fields are optional; at least one must be supplied.
// Role and IsActive are deliberately absent so they cannot be changed by the user.
/// <summary>Self-service patch of the current user's name, email and/or password.</summary>
/// <param name="password">New password; supplying it also requires <paramref name="currentPassword"/>.</param>
/// <param name="currentPassword">Existing password, required to authorize a password change.</param>
public record UpdateProfileRequest(
    string? name,
    string? email,
    string? password,
    string? currentPassword);
