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
/// Implements user registration and login, issuing JWTs through the token service.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IAppDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;

    /// <summary>
    /// Creates an authentication service with data, token, and logging dependencies.
    /// </summary>
    public AuthService(IAppDbContext context, ITokenService tokenService, ILogger<AuthService> logger)
    {
        _context = context;
        _tokenService = tokenService;
        _logger = logger;
    }

    /// <summary>
    /// Registers a new user, hashes the password, and returns a signed token for immediate sign-in.
    /// </summary>
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Normalize email so lookups are case-insensitive and free of stray whitespace.
        var email = request.email.Trim().ToLowerInvariant();

        if (await _context.Users.AnyAsync(u => u.email == email))
            throw new ConflictException("Email already registered.");

        Enum.TryParse<UserRole>(request.role, ignoreCase: true, out var role);
        // Unknown or missing roles fall back to the least-privileged role instead of failing registration.
        if (!Enum.IsDefined(typeof(UserRole), role))
            role = UserRole.Customer;

        // Store a salted hash rather than the raw password so a database leak cannot expose credentials.
        var user = new User(request.name, email, PasswordHasher.Hash(request.password), role);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User {UserId} registered with role {Role}", user.Id, role);

        var token = _tokenService.GenerateToken(user.Id, user.email, user.name, user.role.ToString());
        return new AuthResponse(token, user.email, user.name, user.role.ToString());
    }

    /// <summary>
    /// Validates credentials and returns a token for an active user.
    /// </summary>
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var email = request.email.Trim().ToLowerInvariant();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.email == email);

        // Combine all failure reasons into one error so callers cannot probe which field was wrong.
        if (user == null || !user.isActive || !PasswordHasher.Verify(request.password, user.passwordHash))
        {
            _logger.LogWarning("Failed login attempt for email {Email}", email);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        _logger.LogInformation("User {UserId} logged in", user.Id);

        var token = _tokenService.GenerateToken(user.Id, user.email, user.name, user.role.ToString());
        return new AuthResponse(token, user.email, user.name, user.role.ToString());
    }
}
