using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Features.Tickets.Commands.AssignTicket;
using TicketDesk.Application.Features.Tickets.Commands.CreateTicket;
using TicketDesk.Application.Features.Tickets.Commands.DeleteTicket;
using TicketDesk.Application.Features.Tickets.Commands.UpdateTicket;
using TicketDesk.Application.Features.Tickets.Commands.UpdateTicketComments;
using TicketDesk.Application.Features.Tickets.Commands.UpdateTicketStatus;
using TicketDesk.Application.Features.Tickets.Queries.GetAgents;
using TicketDesk.Application.Features.Tickets.Queries.GetCategories;
using TicketDesk.Application.Features.Tickets.Queries.GetTicketById;
using TicketDesk.Application.Features.Tickets.Queries.GetTickets;

namespace TicketDesk.Api.Controllers;

/// <summary>
/// Exposes ticket endpoints for creating, reading, updating, and managing tickets, with role-based restrictions on mutations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the TicketsController class.
    /// </summary>
    public TicketsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // NameIdentifier is the claim that carries the authenticated user's id.
    private Guid UserId => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    private string UserRole => User.FindFirst(ClaimTypes.Role)!.Value;

    /// <summary>
    /// Lists tickets visible to the current user, scoped by their id and role.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tickets = await _mediator.Send(new GetTicketsQuery(UserId, UserRole));
        return Ok(tickets);
    }

    /// <summary>
    /// Retrieves a single ticket by id if the current user is allowed to see it.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var ticket = await _mediator.Send(new GetTicketQuery(id, UserId, UserRole));
        return ticket == null ? NotFound() : Ok(ticket);
    }

    /// <summary>
    /// Creates a ticket on behalf of the current user.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketRequest request)
    {
        var ticket = await _mediator.Send(new CreateTicketCommand(request, UserId, UserRole));
        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

    /// <summary>
    /// Updates an existing ticket; restricted to admins and agents.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Agent")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTicketRequest request)
    {
        var ticket = await _mediator.Send(new UpdateTicketCommand(id, request, UserId));
        return ticket == null ? NotFound() : Ok(ticket);
    }

    /// <summary>
    /// Deletes a ticket by id; restricted to admins.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _mediator.Send(new DeleteTicketCommand(id));
        return deleted ? NoContent() : NotFound();
    }

    /// <summary>
    /// Changes a ticket's status; available to any authenticated user.
    /// </summary>
    [HttpPatch("{id:guid}/status")]

    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTicketStatusRequest request)
    {
        var ok = await _mediator.Send(new UpdateTicketStatusCommand(id, request, UserId));
        return ok ? NoContent() : NotFound();
    }

    /// <summary>
    /// Assigns a ticket to an agent; restricted to admins and agents.
    /// </summary>
    [HttpPost("{id:guid}/assign")]
    [Authorize(Roles = "Admin,Agent")]
    public async Task<IActionResult> Assign(Guid id, [FromBody] AssignTicketRequest request)
    {
        var ok = await _mediator.Send(new AssignTicketCommand(id, request, UserId));
        return ok ? NoContent() : NotFound();
    }

    /// <summary>
    /// Updates a ticket's comments, scoped by the current user's id and role.
    /// </summary>
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateComments(Guid id, [FromBody] UpdateTicketCommentsRequest request)
    {
        var ticket = await _mediator.Send(new UpdateTicketCommentsCommand(id, request, UserId, UserRole));
        return ticket == null ? NotFound() : Ok(ticket);
    }

    /// <summary>
    /// Lists available ticket categories; available to any authenticated user.
    /// </summary>
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _mediator.Send(new GetCategoriesQuery());
        return Ok(categories);
    }

    /// <summary>
    /// Lists available agents; available to any authenticated user.
    /// </summary>
    [HttpGet("agents")]
    public async Task<IActionResult> GetAgents()
    {
        var agents = await _mediator.Send(new GetAgentsQuery());
        return Ok(agents);
    }
}
