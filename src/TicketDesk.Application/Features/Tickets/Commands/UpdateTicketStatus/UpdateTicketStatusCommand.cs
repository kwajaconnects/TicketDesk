using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Tickets.Commands.UpdateTicketStatus;

/// <summary>
/// Requests a status change for a ticket. Returns true when the transition was applied.
/// </summary>
/// <param name="Id">Id of the ticket whose status changes.</param>
/// <param name="Request">Target status and optional note.</param>
/// <param name="ChangedById">Id of the user making the change, recorded in history.</param>
public record UpdateTicketStatusCommand(Guid Id, UpdateTicketStatusRequest Request, Guid ChangedById) : IRequest<bool>;
