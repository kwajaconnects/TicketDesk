using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Categories.Commands.CreateCategory;

/// <summary>
/// Requests creation of a new category. Returns the created category.
/// </summary>
/// <param name="Request">Category name and optional description.</param>
public record CreateCategoryCommand(CreateCategoryRequest Request) : IRequest<CategoryDto>;
