using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Users.Queries.GetUsersByRole;

/// <summary>
/// Requests users holding a specific role. Returns matching users ordered by name.
/// </summary>
/// <param name="role">Role name to filter by; unrecognized values are rejected.</param>
public record GetUsersByRoleQuery(string role) : IRequest<List<UserDto>>;
