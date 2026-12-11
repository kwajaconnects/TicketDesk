using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Interfaces;

/// <summary>
/// Account registration and login, both returning a signed token along with the user's identity.
/// </summary>
public interface IAuthService
{
    /// <summary>Creates an account from the supplied credentials and signs the new user in.</summary>
    Task<AuthResponse> RegisterAsync(RegisterRequest request);

    /// <summary>Authenticates credentials and signs in an active, verified user.</summary>
    Task<AuthResponse> LoginAsync(LoginRequest request);
}
