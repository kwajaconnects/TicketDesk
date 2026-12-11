using MediatR;

namespace TicketDesk.Application.Features.Categories.Commands.DeleteCategory;

/// <summary>
/// Requests removal of a category. Returns true when an active category was deactivated, false otherwise.
/// </summary>
/// <param name="Id">Id of the category to deactivate.</param>
public record DeleteCategoryCommand(Guid Id) : IRequest<bool>;
