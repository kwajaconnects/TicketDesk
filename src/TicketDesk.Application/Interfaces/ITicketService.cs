using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Interfaces;

/// <summary>
/// Ticket operations that receive the caller's identity and role so access can be enforced.
/// </summary>
public interface ITicketService
{
    /// <summary>Lists only the tickets visible to the given user and role.</summary>
    Task<List<TicketDto>> GetAllAsync(Guid userId, string userRole);

    /// <summary>Returns a ticket the caller may view, or null when it is missing or hidden.</summary>
    Task<TicketDto?> GetByIdAsync(Guid id, Guid userId, string userRole);

    /// <summary>Opens a ticket on behalf of the given author.</summary>
    Task<TicketDto> CreateAsync(CreateTicketRequest request, Guid createdById, string userRole);

    /// <summary>Edits ticket fields and records who made the change.</summary>
    Task<TicketDto?> UpdateAsync(Guid id, UpdateTicketRequest request, Guid changedById);

    /// <summary>Deletes a ticket; returns false when the id is unknown.</summary>
    Task<bool> DeleteAsync(Guid id);

    /// <summary>Transitions a ticket to a new status and records the actor.</summary>
    Task<bool> UpdateStatusAsync(Guid id, UpdateTicketStatusRequest request, Guid changedById);

    /// <summary>Assigns a ticket to an agent and records the actor.</summary>
    Task<bool> AssignAsync(Guid id, AssignTicketRequest request, Guid changedById);

    // Comments are part of the ticket: they are added/removed only via these
    // ticket operations, never through an independent comment resource.
    /// <summary>Adds and removes comments on a ticket, subject to the caller's access rights.</summary>
    Task<TicketDto?> UpdateCommentsAsync(
        Guid ticketId,
        UpdateTicketCommentsRequest request,
        Guid userId,
        string userRole);
}
