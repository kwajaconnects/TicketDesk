using MediatR;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Tickets.Commands.DeleteTicket;

/// <summary>
/// Handles ticket deletion. A missing ticket is treated as a no-op and returns false instead of throwing.
/// </summary>
public class DeleteTicketCommandHandler : IRequestHandler<DeleteTicketCommand, bool>
{
    private readonly ITicketService _ticketService;

    /// <summary>Initializes the handler with the ticket service.</summary>
    public DeleteTicketCommandHandler(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    /// <summary>
    /// Deletes the ticket and reports whether anything was removed.
    /// </summary>
    public Task<bool> Handle(DeleteTicketCommand request, CancellationToken cancellationToken) =>
        _ticketService.DeleteAsync(request.Id);
}
