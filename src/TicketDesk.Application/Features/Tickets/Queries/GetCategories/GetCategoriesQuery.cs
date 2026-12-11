using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Tickets.Queries.GetCategories;

/// <summary>
/// Requests all active categories. Returns the available categories ordered by name.
/// </summary>
public record GetCategoriesQuery : IRequest<List<CategoryDto>>;
