using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Tickets.Queries.GetTickets;

/// <summary>
/// Requests the tickets visible to a user. Returns all tickets for agents and admins, or only the caller's own tickets for customers.
/// </summary>
/// <param name="UserId">Authenticated user's id, used to filter customer-owned tickets.</param>
/// <param name="UserRole">Role that determines whether ownership filtering applies.</param>
public record GetTicketsQuery(Guid UserId, string UserRole) : IRequest<List<TicketDto>>;
