using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Users.Commands.UpdateUser;

/// <summary>
/// Requests an administrative update of a user's details. Returns the updated user, or null when not found.
/// </summary>
/// <param name="id">Id of the user to update.</param>
/// <param name="request">New name, email, role and active state.</param>
public record UpdateUserCommand(Guid id, UpdateUserRequest request) : IRequest<UserDto?>;
