using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Tickets.Commands.UpdateTicket;

/// <summary>
/// Handles ticket detail updates. The domain entity rejects edits to closed tickets and records a same-status history entry for the changer.
/// </summary>
public class UpdateTicketCommandHandler : IRequestHandler<UpdateTicketCommand, TicketDto?>
{
    private readonly ITicketService _ticketService;

    /// <summary>Initializes the handler with the ticket service.</summary>
    public UpdateTicketCommandHandler(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    /// <summary>
    /// Applies the edits and returns the updated ticket, or null when the ticket does not exist.
    /// </summary>
    public Task<TicketDto?> Handle(UpdateTicketCommand request, CancellationToken cancellationToken) =>
        _ticketService.UpdateAsync(request.Id, request.Request, request.ChangedById);
}
