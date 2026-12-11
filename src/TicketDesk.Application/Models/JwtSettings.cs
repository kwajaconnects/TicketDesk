namespace TicketDesk.Application.Models;

/// <summary>
/// Configuration bound from the JWT section, used when signing and validating issued tokens.
/// </summary>
public class JwtSettings
{
    /// <summary>Symmetric HMAC signing key; must be kept secret and long enough for HMAC-SHA256.</summary>
    public string Secret { get; set; } = string.Empty;

    /// <summary>Token lifetime in minutes, measured from issuance.</summary>
    public int ExpiryMinutes { get; set; } = 600;

    /// <summary>Issuer written into generated tokens and checked when they are validated.</summary>
    public string Issuer { get; set; } = "TicketDesk";

    /// <summary>Audience written into generated tokens and checked when they are validated.</summary>
    public string Audience { get; set; } = "TicketDesk";
}
