using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Tickets.Commands.AssignTicket;

/// <summary>
/// Requests assignment of a ticket to an agent. Returns true when the ticket was found and assigned.
/// </summary>
/// <param name="Id">Id of the ticket to assign.</param>
/// <param name="Request">Id of the agent to assign to.</param>
/// <param name="ChangedById">Id of the user performing the assignment, recorded in history.</param>
public record AssignTicketCommand(Guid Id, AssignTicketRequest Request, Guid ChangedById) : IRequest<bool>;
