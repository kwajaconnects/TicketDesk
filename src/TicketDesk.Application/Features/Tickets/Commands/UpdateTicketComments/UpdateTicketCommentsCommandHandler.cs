using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Tickets.Commands.UpdateTicketComments;

/// <summary>
/// Handles comment edits. Only Customers and Admins are allowed: customers may act only on their own tickets and delete only their own comments, while admins cannot add comments.
/// </summary>
public class UpdateTicketCommentsCommandHandler : IRequestHandler<UpdateTicketCommentsCommand, TicketDto?>
{
    private readonly ITicketService _ticketService;

    /// <summary>Initializes the handler with the ticket service.</summary>
    public UpdateTicketCommentsCommandHandler(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    /// <summary>
    /// Applies the comment changes and returns the updated ticket, or null when it does not exist.
    /// </summary>
    public Task<TicketDto?> Handle(UpdateTicketCommentsCommand request, CancellationToken cancellationToken) =>
        // Ownership and per-comment author checks are enforced in the service, not here.
        _ticketService.UpdateCommentsAsync(request.TicketId, request.Request, request.UserId, request.UserRole);
}
