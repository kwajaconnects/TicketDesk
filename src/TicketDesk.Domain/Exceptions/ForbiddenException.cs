namespace TicketDesk.Domain.Exceptions;

/// <summary>
/// Thrown when a user lacks permission to perform the requested operation.
/// </summary>
public class ForbiddenException : Exception
{
    /// <summary>
    /// Creates the exception with a message describing the denial.
    /// </summary>
    public ForbiddenException(string message) : base(message) { }
}
