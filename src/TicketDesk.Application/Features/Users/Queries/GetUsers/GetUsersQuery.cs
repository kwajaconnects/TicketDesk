using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Users.Queries.GetUsers;

/// <summary>
/// Requests all registered users. Returns every user ordered by name, including inactive accounts.
/// </summary>
public record GetUsersQuery : IRequest<List<UserDto>>;
