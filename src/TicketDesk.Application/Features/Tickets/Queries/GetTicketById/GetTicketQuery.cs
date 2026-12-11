using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Tickets.Queries.GetTicketById;

/// <summary>
/// Requests a single ticket by id. Returns the ticket when the caller may see it, otherwise null.
/// </summary>
/// <param name="Id">Id of the ticket to retrieve.</param>
/// <param name="UserId">Authenticated user's id, used for customer ownership checks.</param>
/// <param name="UserRole">Role that determines whether ownership filtering applies.</param>
public record GetTicketQuery(Guid Id, Guid UserId, string UserRole) : IRequest<TicketDto?>;
