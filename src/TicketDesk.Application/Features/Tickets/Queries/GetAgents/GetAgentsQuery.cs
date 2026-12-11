using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Tickets.Queries.GetAgents;

/// <summary>
/// Requests the agents eligible for ticket assignment. Returns active users with the Agent role.
/// </summary>
public record GetAgentsQuery : IRequest<List<UserDto>>;
