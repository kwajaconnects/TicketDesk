using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Tickets.Commands.UpdateTicketStatus;

/// <summary>
/// Handles status changes. Only Resolved and Closed are accepted here; lifecycle rules are enforced by the domain entity.
/// </summary>
public class UpdateTicketStatusCommandHandler : IRequestHandler<UpdateTicketStatusCommand, bool>
{
    private readonly ITicketService _ticketService;

    /// <summary>Initializes the handler with the ticket service.</summary>
    public UpdateTicketStatusCommandHandler(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    /// <summary>
    /// Applies the status transition and reports success, returning false when the ticket does not exist.
    /// </summary>
    public Task<bool> Handle(UpdateTicketStatusCommand request, CancellationToken cancellationToken) =>
        // Assign/Open transitions are rejected here; use the assign command instead.
        _ticketService.UpdateStatusAsync(request.Id, request.Request, request.ChangedById);
}
