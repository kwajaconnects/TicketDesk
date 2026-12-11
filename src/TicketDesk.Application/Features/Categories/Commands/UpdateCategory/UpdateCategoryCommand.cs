using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Categories.Commands.UpdateCategory;

/// <summary>
/// Requests edits to a category's name and description. Returns the updated category, or null when it is missing or inactive.
/// </summary>
/// <param name="Id">Id of the category to update.</param>
/// <param name="Request">New name and optional description.</param>
public record UpdateCategoryCommand(Guid Id, UpdateCategoryRequest Request) : IRequest<CategoryDto?>;
