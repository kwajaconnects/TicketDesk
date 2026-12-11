using MediatR;

namespace TicketDesk.Application.Features.Tickets.Commands.DeleteTicket;

/// <summary>
/// Requests deletion of a ticket by id. Returns true when a ticket was removed, false when none existed.
/// </summary>
/// <param name="Id">Id of the ticket to delete.</param>
public record DeleteTicketCommand(Guid Id) : IRequest<bool>;
