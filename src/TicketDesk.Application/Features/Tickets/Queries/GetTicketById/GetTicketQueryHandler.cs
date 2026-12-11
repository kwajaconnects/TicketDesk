using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Tickets.Queries.GetTicketById;

/// <summary>
/// Handles single-ticket retrieval. Customers can only read tickets they created; agents and admins can read any ticket.
/// </summary>
public class GetTicketQueryHandler : IRequestHandler<GetTicketQuery, TicketDto?>
{
    private readonly ITicketService _ticketService;

    /// <summary>Initializes the handler with the ticket service.</summary>
    public GetTicketQueryHandler(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    /// <summary>
    /// Returns the requested ticket with its details, or null when it is missing or not visible.
    /// </summary>
    public Task<TicketDto?> Handle(GetTicketQuery request, CancellationToken cancellationToken) =>
        // Ownership filtering is applied in the service only for the Customer role.
        _ticketService.GetByIdAsync(request.Id, request.UserId, request.UserRole);
}
