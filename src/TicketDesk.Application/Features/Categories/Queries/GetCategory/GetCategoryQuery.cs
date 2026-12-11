using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Categories.Queries.GetCategory;

/// <summary>
/// Requests a single category by id. Returns the category, or null when it is missing or inactive.
/// </summary>
/// <param name="Id">Id of the category to retrieve.</param>
public record GetCategoryQuery(Guid Id) : IRequest<CategoryDto?>;
