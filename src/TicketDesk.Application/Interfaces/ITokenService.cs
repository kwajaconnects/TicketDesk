namespace TicketDesk.Application.Interfaces;

/// <summary>
/// Issues the signed JWTs that carry a user's identity and role to API clients.
/// </summary>
public interface ITokenService
{
    /// <summary>Builds a signed token with identity and role claims that expires per JwtSettings.</summary>
    string GenerateToken(Guid userId, string email, string name, string role);
}
