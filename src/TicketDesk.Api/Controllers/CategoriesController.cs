using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Features.Categories.Commands.CreateCategory;
using TicketDesk.Application.Features.Categories.Commands.DeleteCategory;
using TicketDesk.Application.Features.Categories.Commands.UpdateCategory;
using TicketDesk.Application.Features.Categories.Queries.GetCategory;
using TicketDesk.Application.Features.Tickets.Queries.GetCategories;

namespace TicketDesk.Api.Controllers;

/// <summary>
/// Manages ticket categories, with read access for authenticated users and write access for admins.
/// </summary>
[ApiController]
[Route("api/categories")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the CategoriesController class.
    /// </summary>
    public CategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Lists all ticket categories; available to any authenticated user.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _mediator.Send(new GetCategoriesQuery());
        return Ok(categories);
    }

    /// <summary>
    /// Retrieves a single category by id; available to any authenticated user.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var category = await _mediator.Send(new GetCategoryQuery(id));
        return category == null ? NotFound() : Ok(category);
    }

    /// <summary>
    /// Creates a new category; restricted to admins.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request)
    {
        var category = await _mediator.Send(new CreateCategoryCommand(request));
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    /// <summary>
    /// Updates an existing category; restricted to admins.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryRequest request)
    {
        var category = await _mediator.Send(new UpdateCategoryCommand(id, request));
        return category == null ? NotFound() : Ok(category);
    }

    /// <summary>
    /// Deletes a category by id; restricted to admins.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _mediator.Send(new DeleteCategoryCommand(id));
        return deleted ? NoContent() : NotFound();
    }
}
