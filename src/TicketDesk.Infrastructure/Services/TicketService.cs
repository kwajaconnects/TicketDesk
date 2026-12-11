using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TicketDesk.Application.Data;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;
using TicketDesk.Domain.Entities;
using TicketDesk.Domain.Enums;
using TicketDesk.Domain.Exceptions;

namespace TicketDesk.Infrastructure.Services;

/// <summary>
/// Handles ticket CRUD, status changes, assignment, and comment updates with role-aware access.
/// </summary>
public class TicketService : ITicketService
{
    private readonly IAppDbContext _context;
    private readonly ILogger<TicketService> _logger;

    /// <summary>
    /// Creates a ticket service with data and logging dependencies.
    /// </summary>
    public TicketService(IAppDbContext context, ILogger<TicketService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Lists tickets newest first, restricting customers to the ones they created.
    /// </summary>
    public async Task<List<TicketDto>> GetAllAsync(Guid userId, string userRole)
    {
        Enum.TryParse<UserRole>(userRole, ignoreCase: true, out var role);

        var query = TicketsWithDetails();
        // Customers may only see their own tickets; agents and admins see all of them.
        if (role == UserRole.Customer)
            query = query.Where(t => t.CreatedById == userId);

        var tickets = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return tickets.Select(MapToDto).ToList();
    }

    /// <summary>
    /// Returns a single ticket with details, or null when it is absent or outside the caller's access.
    /// </summary>
    public async Task<TicketDto?> GetByIdAsync(Guid id, Guid userId, string userRole)
    {
        Enum.TryParse<UserRole>(userRole, ignoreCase: true, out var role);

        var query = TicketsWithDetails();
        // Apply the same ownership filter as the list query so customers cannot read others' tickets.
        if (role == UserRole.Customer)
            query = query.Where(t => t.CreatedById == userId);

        var ticket = await query.FirstOrDefaultAsync(t => t.Id == id);
        return ticket == null ? null : MapToDto(ticket);
    }

    /// <summary>
    /// Creates a ticket with any initial comments and returns it with related details.
    /// </summary>
    public async Task<TicketDto> CreateAsync(CreateTicketRequest request, Guid createdById, string userRole)
    {
        Enum.TryParse<UserRole>(userRole, ignoreCase: true, out var role);
        // Only customers and agents may seed a ticket with comments on creation.
        if (role is not (UserRole.Customer or UserRole.Agent) && (request.Comments?.Count ?? 0) > 0)
            throw new ForbiddenException("You are not allowed to add comments.");

        Enum.TryParse<TicketPriority>(request.Priority, ignoreCase: true, out var priority);

        var ticket = new Ticket(request.Title, request.Description, priority, request.CategoryId, createdById);

        // Comments belong to the ticket. Adding them before the single
        // SaveChanges makes the ticket and all its comments succeed or fail
        // together, in one transaction.
        foreach (var comment in request.Comments ?? [])
            ticket.AddComment(createdById, comment.Body);

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Ticket {TicketId} created by {UserId} with {CommentCount} comments",
            ticket.Id, createdById, ticket.Comments.Count);

        var created = await TicketsWithDetails().FirstOrDefaultAsync(t => t.Id == ticket.Id) ?? ticket;
        return MapToDto(created);
    }

    /// <summary>
    /// Applies edits to a ticket and records who made the change, or returns null if absent.
    /// </summary>
    public async Task<TicketDto?> UpdateAsync(Guid id, UpdateTicketRequest request, Guid changedById)
    {
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null) return null;

        Enum.TryParse<TicketPriority>(request.Priority, ignoreCase: true, out var priority);
        ticket.Update(request.Title, request.Description, priority, request.CategoryId, changedById);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Ticket {TicketId} updated by {UserId}", id, changedById);

        var updated = await TicketsWithDetails().FirstOrDefaultAsync(t => t.Id == id);
        return updated == null ? null : MapToDto(updated);
    }

    /// <summary>
    /// Deletes a ticket and, through the configured cascade, its comments and history.
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null) return false;

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Ticket {TicketId} deleted", id);
        return true;
    }

    /// <summary>
    /// Transitions a ticket to Resolved or Closed and logs a history entry.
    /// </summary>
    public async Task<bool> UpdateStatusAsync(Guid id, UpdateTicketStatusRequest request, Guid changedById)
    {
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null) return false;

        Enum.TryParse<TicketStatus>(request.Status, ignoreCase: true, out var newStatus);

        switch (newStatus)
        {
            case TicketStatus.Resolved:
                ticket.Resolve(changedById, request.Note);
                break;
            case TicketStatus.Closed:
                ticket.Close(changedById, request.Note);
                break;
            case TicketStatus.Assigned:
            case TicketStatus.Open:
                // Assignment has a dedicated endpoint so it can validate the target agent.
                throw new InvalidOperationException($"Use the assign endpoint to set status to {newStatus}.");
            default:
                throw new InvalidOperationException("Invalid status transition.");
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation("Ticket {TicketId} status changed to {Status} by {UserId}", id, newStatus, changedById);
        return true;
    }

    /// <summary>
    /// Assigns a ticket to an existing agent and records the change.
    /// </summary>
    public async Task<bool> AssignAsync(Guid id, AssignTicketRequest request, Guid changedById)
    {
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null) return false;

        var agent = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.AgentId);
        if (agent == null) throw new InvalidOperationException("Agent not found.");

        ticket.Assign(agent, changedById);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Ticket {TicketId} assigned to {AgentId} by {UserId}", id, request.AgentId, changedById);
        return true;
    }

    /// <summary>
    /// Adds and removes comments on a ticket according to the caller's role and ownership.
    /// </summary>
    public async Task<TicketDto?> UpdateCommentsAsync(
        Guid ticketId,
        UpdateTicketCommentsRequest request,
        Guid userId,
        string userRole)
    {
        Enum.TryParse<UserRole>(userRole, ignoreCase: true, out var role);
        // Only customers (on their own tickets) and admins may modify comments.
        if (role is not (UserRole.Customer or UserRole.Admin))
            throw new ForbiddenException("You are not allowed to modify comments.");

        var ticket = await TicketsWithDetails().FirstOrDefaultAsync(t => t.Id == ticketId);
        if (ticket == null) return null;

        if (role == UserRole.Customer && ticket.CreatedById != userId)
            throw new ForbiddenException("You can only act on tickets you own.");

        if (role == UserRole.Admin && (request.CommentsToAdd?.Count ?? 0) > 0)
            throw new ForbiddenException("Administrators can read and delete comments, but cannot add them.");

        foreach (var comment in request.CommentsToAdd ?? [])
            ticket.AddComment(userId, comment.Body);

        foreach (var commentId in request.CommentIdsToRemove ?? [])
        {
            var comment = ticket.Comments.FirstOrDefault(c => c.Id == commentId)
                ?? throw new KeyNotFoundException("Comment not found on this ticket.");

            if (role == UserRole.Customer && comment.AuthorId != userId)
                throw new ForbiddenException("You can only delete your own comments.");

            if (!ticket.RemoveComment(commentId))
                throw new KeyNotFoundException("Comment not found on this ticket.");
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation("Comments of ticket {TicketId} updated by {UserId} ({Role})",
            ticketId, userId, userRole);

        var updated = await TicketsWithDetails().FirstOrDefaultAsync(t => t.Id == ticketId);
        return updated == null ? null : MapToDto(updated);
    }

    private IQueryable<Ticket> TicketsWithDetails() => _context.Tickets
        .Include(t => t.Category)
        .Include(t => t.CreatedBy)
        .Include(t => t.AssignedTo)
        .Include(t => t.Comments).ThenInclude(c => c.Author)
        .Include(t => t.History).ThenInclude(h => h.ChangedBy);

    // SQL Server datetime2 values come back with Kind=Unspecified while
    // freshly created entities carry Kind=Utc. Normalise so the same instant
    // is always serialised identically (important when a comment is removed
    // and the ticket itself must look unchanged).
    private static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);
    private static DateTime? AsUtc(DateTime? value) => value.HasValue ? AsUtc(value.Value) : null;

    private static TicketDto MapToDto(Ticket t) => new(
        t.Id,
        t.Title,
        t.Description,
        t.Status.ToString(),
        t.Priority.ToString(),
        t.Category?.Name ?? string.Empty,
        t.CreatedById,
        t.CreatedBy?.name ?? string.Empty,
        t.AssignedToId,
        t.AssignedTo?.name,
        AsUtc(t.CreatedAt),
        AsUtc(t.UpdatedAt),
        (t.Comments ?? new List<Comment>()).Select(c => new CommentDto(c.Id, c.AuthorId, c.Author?.name ?? string.Empty, c.Body, AsUtc(c.CreatedAt))).ToList(),
        (t.History ?? new List<TicketHistory>()).Select(h => new TicketHistoryDto(h.Id, h.ChangedBy?.name ?? string.Empty, h.FromStatus.ToString(), h.ToStatus.ToString(), h.Note, AsUtc(h.CreatedAt))).ToList()
    );
}
