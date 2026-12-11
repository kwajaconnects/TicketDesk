using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TicketDesk.Application.Interfaces;
using TicketDesk.Application.Models;

namespace TicketDesk.Infrastructure.Services;

/// <summary>
/// Issues signed JWTs carrying the caller's identity and role.
/// </summary>
public class TokenService : ITokenService
{
    private readonly JwtSettings _settings;

    /// <summary>
    /// Creates a token service from the configured JWT settings.
    /// </summary>
    public TokenService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    /// <summary>
    /// Builds a signed JWT containing the user's id, email, name, and role.
    /// </summary>
    public string GenerateToken(Guid userId, string email, string name, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            // NameIdentifier is the standard claim handlers read to resolve the current user id.
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Name, name),
            new Claim(ClaimTypes.Role, role),
        };

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
