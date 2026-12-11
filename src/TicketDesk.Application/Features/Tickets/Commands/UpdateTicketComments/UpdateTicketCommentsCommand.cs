using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Tickets.Commands.UpdateTicketComments;

// Comments are changed as part of the ticket, never through a standalone
// comment endpoint. Author/ownership decisions are made from the authenticated
// user's id and role, not from the request body.
/// <summary>
/// Requests additions and removals of comments on a ticket. Returns the updated ticket, or null when it does not exist.
/// </summary>
/// <param name="TicketId">Id of the ticket whose comments change.</param>
/// <param name="Request">Comment bodies to add and comment ids to remove.</param>
/// <param name="UserId">Authenticated user's id, used for ownership checks and as author of new comments.</param>
/// <param name="UserRole">Role used to enforce who may add or delete comments.</param>
public record UpdateTicketCommentsCommand(
    Guid TicketId,
    UpdateTicketCommentsRequest Request,
    Guid UserId,
    string UserRole) : IRequest<TicketDto?>;
