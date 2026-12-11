namespace TicketDesk.Application.DTOs;

/// <summary>Complete ticket view, including its comments and status-change history.</summary>
/// <param name="CategoryName">Human-readable category label instead of the raw id.</param>
/// <param name="AssignedToName">Null until an agent is assigned.</param>
public record TicketDto(
    Guid Id,
    string Title,
    string Description,
    string Status,
    string Priority,
    string CategoryName,
    Guid CreatedById,
    string CreatedByName,
    Guid? AssignedToId,
    string? AssignedToName,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    List<CommentDto> Comments,
    List<TicketHistoryDto> History
);

/// <summary>Payload for opening a ticket, optionally with its first comments.</summary>
/// <param name="Priority">Priority name parsed case-insensitively into <c>TicketPriority</c>.</param>
/// <param name="Comments">Optional initial comments, each checked by the comment validator.</param>
public record CreateTicketRequest(
    string Title,
    string Description,
    Guid CategoryId,
    string Priority,
    List<CommentRequest>? Comments = null);

/// <summary>Updates the editable fields of an existing ticket.</summary>
public record UpdateTicketRequest(string Title, string Description, Guid CategoryId, string Priority);

/// <summary>Adds and/or removes comments on a ticket in one operation.</summary>
/// <param name="CommentIdsToRemove">Ids of comments to delete; at least one add or remove is required.</param>
public record UpdateTicketCommentsRequest(
    List<CommentRequest>? CommentsToAdd = null,
    List<Guid>? CommentIdsToRemove = null);

/// <summary>Requests a status transition with an optional audit note.</summary>
/// <param name="Status">Target status name parsed case-insensitively into <c>TicketStatus</c>.</param>
/// <param name="Note">Optional explanation recorded in the ticket history.</param>
public record UpdateTicketStatusRequest(string Status, string? Note);

/// <summary>Assigns a ticket to an agent.</summary>
public record AssignTicketRequest(Guid AgentId);

/// <summary>A comment returned to clients, including its author and creation time.</summary>
public record CommentDto(Guid Id, Guid AuthorId, string AuthorName, string Body, DateTime CreatedAt);
// Input for a comment embedded in a ticket. The author is always the
// authenticated user and is deliberately not accepted from the body.
/// <summary>Comment text supplied by the authenticated user.</summary>
public record CommentRequest(string Body);

/// <summary>Audit entry describing one status transition on a ticket.</summary>
public record TicketHistoryDto(Guid Id, string ChangedBy, string FromStatus, string ToStatus, string? Note, DateTime CreatedAt);

/// <summary>Category summary used in ticket views and catalog listings.</summary>
public record CategoryDto(Guid Id, string Name, string? Description);

/// <summary>Payload for adding a category.</summary>
public record CreateCategoryRequest(string Name, string? Description);

/// <summary>Payload for renaming or re-describing a category.</summary>
public record UpdateCategoryRequest(string Name, string? Description);
