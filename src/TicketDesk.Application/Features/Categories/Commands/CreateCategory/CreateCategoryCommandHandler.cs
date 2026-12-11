using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Categories.Commands.CreateCategory;

/// <summary>
/// Handles category creation. New categories are created active and are immediately available for tickets.
/// </summary>
public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    private readonly ICategoryService _categoryService;

    /// <summary>Initializes the handler with the category service.</summary>
    public CreateCategoryCommandHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>
    /// Creates the category and returns its details.
    /// </summary>
    public Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken) =>
        _categoryService.CreateAsync(request.Request);
}
