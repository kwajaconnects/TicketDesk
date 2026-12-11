using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Tickets.Commands.UpdateTicket;

/// <summary>
/// Requests edits to an existing ticket's details. Returns the updated ticket, or null when no such ticket exists.
/// </summary>
/// <param name="Id">Id of the ticket to edit.</param>
/// <param name="Request">New title, description, category and priority.</param>
/// <param name="ChangedById">Id of the user making the change, recorded in ticket history.</param>
public record UpdateTicketCommand(Guid Id, UpdateTicketRequest Request, Guid ChangedById) : IRequest<TicketDto?>;
