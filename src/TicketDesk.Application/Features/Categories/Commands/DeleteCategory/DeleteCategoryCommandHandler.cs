using MediatR;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Categories.Commands.DeleteCategory;

/// <summary>
/// Handles category deletion as a soft delete. The category is deactivated because tickets still reference it.
/// </summary>
public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, bool>
{
    private readonly ICategoryService _categoryService;

    /// <summary>Initializes the handler with the category service.</summary>
    public DeleteCategoryCommandHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>
    /// Deactivates the category and reports whether an active category existed.
    /// </summary>
    public Task<bool> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken) =>
        // Soft delete: tickets keep referencing the category after it is hidden.
        _categoryService.DeleteAsync(request.Id);
}
