using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Tickets.Commands.AssignTicket;

/// <summary>
/// Handles ticket assignment. Only Open or Assigned tickets can be reassigned, and the target must be an active agent.
/// </summary>
public class AssignTicketCommandHandler : IRequestHandler<AssignTicketCommand, bool>
{
    private readonly ITicketService _ticketService;

    /// <summary>Initializes the handler with the ticket service.</summary>
    public AssignTicketCommandHandler(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    /// <summary>
    /// Assigns the ticket and records the change, returning false when the ticket does not exist.
    /// </summary>
    public Task<bool> Handle(AssignTicketCommand request, CancellationToken cancellationToken) =>
        _ticketService.AssignAsync(request.Id, request.Request, request.ChangedById);
}
