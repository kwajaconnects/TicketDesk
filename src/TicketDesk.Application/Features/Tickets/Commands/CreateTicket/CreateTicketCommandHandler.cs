using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Tickets.Commands.CreateTicket;

/// <summary>
/// Handles ticket creation. Only Customers and Agents may attach comments; other roles are forbidden from adding them.
/// </summary>
public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, TicketDto>
{
    private readonly ITicketService _ticketService;

    /// <summary>Initializes the handler with the ticket service.</summary>
    public CreateTicketCommandHandler(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    /// <summary>
    /// Creates the ticket for the authenticated user and returns the saved ticket with its comments.
    /// </summary>
    public Task<TicketDto> Handle(CreateTicketCommand request, CancellationToken cancellationToken) =>
        _ticketService.CreateAsync(request.Request, request.CreatedById, request.UserRole);
}
