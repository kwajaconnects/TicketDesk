using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TicketDesk.Application.Data;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;
using TicketDesk.Application.Security;
using TicketDesk.Domain.Entities;
using TicketDesk.Domain.Enums;
using TicketDesk.Domain.Exceptions;

namespace TicketDesk.Infrastructure.Services;

/// <summary>
/// Manages user queries, profile updates, and deactivation.
/// </summary>
public class UserService : IUserService
{
    private readonly IAppDbContext _context;
    private readonly ILogger<UserService> _logger;

    /// <summary>
    /// Creates a user service with data and logging dependencies.
    /// </summary>
    public UserService(IAppDbContext context, ILogger<UserService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Lists all users ordered by name.
    /// </summary>
    public async Task<List<UserDto>> GetAllAsync()
    {
        return await _context.Users
            .OrderBy(u => u.name)
            .Select(u => new UserDto(u.Id, u.name, u.email, u.role.ToString(), u.isActive))
            .ToListAsync();
    }

    /// <summary>
    /// Lists users holding a specific valid role.
    /// </summary>
    public async Task<List<UserDto>> GetByRoleAsync(string role)
    {
        // Reject unknown roles up front so callers get a clear error instead of a silently empty list.
        if (!Enum.TryParse<UserRole>(role, ignoreCase: true, out var parsed) || !Enum.IsDefined(typeof(UserRole), parsed))
            throw new InvalidOperationException($"Invalid role '{role}'. Valid roles: Customer, Agent, Admin.");

        return await _context.Users
            .Where(u => u.role == parsed)
            .OrderBy(u => u.name)
            .Select(u => new UserDto(u.Id, u.name, u.email, u.role.ToString(), u.isActive))
            .ToListAsync();
    }

    /// <summary>
    /// Lists active agents available for ticket assignment.
    /// </summary>
    public async Task<List<UserDto>> GetAgentsAsync()
    {
        return await _context.Users
            .Where(u => u.role == UserRole.Agent && u.isActive)
            .OrderBy(u => u.name)
            .Select(u => new UserDto(u.Id, u.name, u.email, u.role.ToString(), u.isActive))
            .ToListAsync();
    }

    /// <summary>
    /// Returns a user by id, or null when no such user exists.
    /// </summary>
    public async Task<UserDto?> GetByIdAsync(Guid id)
    {
        var u = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        return u == null ? null : MapToDto(u);
    }

    /// <summary>
    /// Applies an administrative update to a user's name, email, role, and active flag.
    /// </summary>
    public async Task<UserDto?> UpdateAsync(Guid id, UpdateUserRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return null;

        Enum.TryParse<UserRole>(request.role, ignoreCase: true, out var role);
        if (!Enum.IsDefined(typeof(UserRole), role))
            throw new InvalidOperationException("Invalid user role.");

        user.Update(request.name, request.email, role, request.isActive);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User {UserId} updated", id);
        return MapToDto(user);
    }

    // Self-service: name, email and password only. Role and IsActive are never touched.
    /// <summary>
    /// Updates a user's own name, email, and optionally password; role and active status are left intact.
    /// </summary>
    public async Task<UserDto?> UpdateProfileAsync(Guid id, UpdateProfileRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return null;

        var name = request.name ?? user.name;
        var email = (request.email ?? user.email).Trim().ToLowerInvariant();

        if (!string.Equals(email, user.email, StringComparison.Ordinal)
            && await _context.Users.AnyAsync(u => u.email == email && u.Id != id))
            throw new ConflictException("Email already registered.");

        if (request.password is not null)
        {
            if (request.currentPassword is null || !PasswordHasher.Verify(request.currentPassword, user.passwordHash))
                throw new UnauthorizedAccessException("Current password is incorrect.");

            user.ChangePassword(PasswordHasher.Hash(request.password));
        }

        user.UpdateProfile(name, email);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User {UserId} updated their own profile", id);
        return MapToDto(user);
    }

    /// <summary>
    /// Deactivates a user rather than deleting them, preserving historical tickets and comments.
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return false;

        // Soft delete: keep historical tickets and comments intact.
        user.SetActive(false);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User {UserId} deactivated", id);
        return true;
    }

    private static UserDto MapToDto(User u) => new(u.Id, u.name, u.email, u.role.ToString(), u.isActive);
}
