namespace TicketDesk.Domain.Exceptions;

/// <summary>
/// Base exception for violations of domain rules within the TicketDesk domain.
/// </summary>
public class DomainException : Exception
{
    /// <summary>
    /// Creates the exception with a message describing the violation.
    /// </summary>
    public DomainException(string message) : base(message) { }
} 