using TicketDesk.Domain.Exceptions;

namespace TicketDesk.Domain.Common;

/// <summary>
/// Validation helpers that enforce domain invariants and raise domain exceptions when they are violated.
/// </summary>
public static class Guard
{
    /// <summary>
    /// Ensures a string is non-blank and within a maximum length, returning its trimmed value; throws otherwise.
    /// </summary>
    public static string AgainstNullOrWhiteSpace(string? value, string fieldName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException($"{fieldName} is required.");

        // Trim before measuring so surrounding whitespace does not consume the length budget.
        value = value.Trim();

        if (value.Length > maxLength)
            throw new DomainException($"{fieldName} must be {maxLength} characters or fewer.");

        return value;
    }
}