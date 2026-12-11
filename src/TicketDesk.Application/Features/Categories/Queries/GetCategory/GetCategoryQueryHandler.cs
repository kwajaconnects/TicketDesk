using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Categories.Queries.GetCategory;

/// <summary>
/// Handles single-category retrieval. Inactive (soft-deleted) categories are treated as not found.
/// </summary>
public class GetCategoryQueryHandler : IRequestHandler<GetCategoryQuery, CategoryDto?>
{
    private readonly ICategoryService _categoryService;

    /// <summary>Initializes the handler with the category service.</summary>
    public GetCategoryQueryHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>
    /// Returns the requested active category, or null when unavailable.
    /// </summary>
    public Task<CategoryDto?> Handle(GetCategoryQuery request, CancellationToken cancellationToken) =>
        _categoryService.GetByIdAsync(request.Id);
}
