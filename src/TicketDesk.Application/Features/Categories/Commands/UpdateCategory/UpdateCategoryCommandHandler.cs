using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Categories.Commands.UpdateCategory;

/// <summary>
/// Handles category updates. Inactive (soft-deleted) categories are ignored and yield no result.
/// </summary>
public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, CategoryDto?>
{
    private readonly ICategoryService _categoryService;

    /// <summary>Initializes the handler with the category service.</summary>
    public UpdateCategoryCommandHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>
    /// Updates an active category and returns the result, or null when it is unavailable.
    /// </summary>
    public Task<CategoryDto?> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken) =>
        _categoryService.UpdateAsync(request.Id, request.Request);
}
