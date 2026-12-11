namespace TicketDesk.Domain.Exceptions;

/// <summary>
/// Thrown when a requested operation conflicts with the current state of a resource.
/// </summary>
public class ConflictException : Exception
{
    /// <summary>
    /// Creates the exception with a message describing the conflict.
    /// </summary>
    public ConflictException(string message) : base(message) { }
}
