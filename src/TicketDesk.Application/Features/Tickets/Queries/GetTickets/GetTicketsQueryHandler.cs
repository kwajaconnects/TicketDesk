using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Tickets.Queries.GetTickets;

/// <summary>
/// Handles ticket listing. Customers are restricted to tickets they created; agents and admins see every ticket.
/// </summary>
public class GetTicketsQueryHandler : IRequestHandler<GetTicketsQuery, List<TicketDto>>
{
    private readonly ITicketService _ticketService;

    /// <summary>Initializes the handler with the ticket service.</summary>
    public GetTicketsQueryHandler(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    /// <summary>
    /// Returns the tickets visible to the caller, newest first.
    /// </summary>
    public Task<List<TicketDto>> Handle(GetTicketsQuery request, CancellationToken cancellationToken) =>
        // Customer-only filtering is applied in the service using the supplied id and role.
        _ticketService.GetAllAsync(request.UserId, request.UserRole);
}
