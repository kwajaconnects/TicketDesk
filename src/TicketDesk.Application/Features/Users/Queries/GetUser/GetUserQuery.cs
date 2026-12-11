using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Users.Queries.GetUser;

/// <summary>
/// Requests a single user by id. Returns the user, or null when no such account exists.
/// </summary>
/// <param name="id">Id of the user to retrieve.</param>
public record GetUserQuery(Guid id) : IRequest<UserDto?>;
