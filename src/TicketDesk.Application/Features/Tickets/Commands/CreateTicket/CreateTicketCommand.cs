using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Tickets.Commands.CreateTicket;

/// <summary>
/// Requests creation of a new ticket from the supplied details, owned by the given user. Returns the created ticket.
/// </summary>
/// <param name="Request">Title, description, category, priority and optional comments for the new ticket.</param>
/// <param name="CreatedById">Id of the authenticated user who will own the ticket.</param>
/// <param name="UserRole">Caller's role; only Customers and Agents may include comments.</param>
public record CreateTicketCommand(CreateTicketRequest Request, Guid CreatedById, string UserRole) : IRequest<TicketDto>;
