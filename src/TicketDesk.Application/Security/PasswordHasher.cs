using System.Security.Cryptography;

namespace TicketDesk.Application.Security;

/// <summary>
/// Creates and verifies salted PBKDF2 (RFC 2898) hashes for stored passwords.
/// </summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int Iterations = 100_000;

    /// <summary>
    /// Derives a key from a fresh random salt and returns the salt and key together for storage.
    /// </summary>
    /// <param name="password">Plain-text password to protect.</param>
    /// <returns>A base64 blob containing the salt followed by the derived key.</returns>
    public static string Hash(string password)
    {
        // A unique salt per password plus a high iteration count defeats rainbow tables and slows brute-force attacks.
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            KeySize);

        var bytes = new byte[SaltSize + KeySize];
        Buffer.BlockCopy(salt, 0, bytes, 0, SaltSize);
        Buffer.BlockCopy(key, 0, bytes, SaltSize, KeySize);

        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Re-derives the key with the stored salt and compares it to the stored hash.
    /// </summary>
    /// <param name="password">Candidate plain-text password.</param>
    /// <param name="hashedPassword">Stored base64 salt-and-key blob.</param>
    /// <returns>True when the password matches; malformed stored hashes count as a mismatch.</returns>
    public static bool Verify(string password, string hashedPassword)
    {
        try
        {
            var bytes = Convert.FromBase64String(hashedPassword);
            if (bytes.Length != SaltSize + KeySize)
                return false;

            var salt = new byte[SaltSize];
            var key = new byte[KeySize];
            Buffer.BlockCopy(bytes, 0, salt, 0, SaltSize);
            Buffer.BlockCopy(bytes, SaltSize, key, 0, KeySize);

            var keyToCheck = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize);

            // Constant-time comparison prevents timing attacks from revealing a matching prefix.
            return CryptographicOperations.FixedTimeEquals(key, keyToCheck);
        }
        catch
        {
            // Treat corrupt or non-base64 legacy values as a failed login rather than surfacing an error.
            return false;
        }
    }
}
