using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Tickets.Queries.GetCategories;

/// <summary>
/// Handles category listing. Only active categories are returned; inactive ones are hidden.
/// </summary>
public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, List<CategoryDto>>
{
    private readonly ICategoryService _categoryService;

    /// <summary>Initializes the handler with the category service.</summary>
    public GetCategoriesQueryHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>
    /// Returns the list of active categories.
    /// </summary>
    public Task<List<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken) =>
        // Soft-deleted (inactive) categories are excluded by the service.
        _categoryService.GetAllAsync();
}
