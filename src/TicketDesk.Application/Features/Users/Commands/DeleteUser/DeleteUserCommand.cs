using MediatR;

namespace TicketDesk.Application.Features.Users.Commands.DeleteUser;

/// <summary>
/// Requests removal of a user. Returns true when the account was deactivated, false when none existed.
/// </summary>
/// <param name="id">Id of the user to deactivate.</param>
public record DeleteUserCommand(Guid id) : IRequest<bool>;
