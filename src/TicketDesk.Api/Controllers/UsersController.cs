using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Features.Users.Commands.DeleteUser;
using TicketDesk.Application.Features.Users.Commands.UpdateProfile;
using TicketDesk.Application.Features.Users.Commands.UpdateUser;
using TicketDesk.Application.Features.Users.Queries.GetUser;
using TicketDesk.Application.Features.Users.Queries.GetUsers;
using TicketDesk.Application.Features.Users.Queries.GetUsersByRole;

namespace TicketDesk.Api.Controllers;

/// <summary>
/// Manages user accounts and profiles, with read access for authenticated users and mutations restricted to admins.
/// </summary>
[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the UsersController class.
    /// </summary>
    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // NameIdentifier is the claim that carries the authenticated user's id.
    private Guid userId => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    /// <summary>
    /// Updates the current user's own name, email, and password; available to any authenticated user.
    /// </summary>
    // Any authenticated user can update their own name, email and password (never their role).
    [HttpPatch("me")]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateProfileRequest request)
    {
        var user = await _mediator.Send(new UpdateProfileCommand(userId, request));
        return user == null ? NotFound() : Ok(user);
    }

    /// <summary>
    /// Lists users; available to any authenticated user.
    /// </summary>
    // Any authenticated user can read users (e.g. to display agent names).
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _mediator.Send(new GetUsersQuery());
        return Ok(users);
    }

    /// <summary>
    /// Lists users filtered by role; available to any authenticated user.
    /// </summary>
    [HttpGet("role/{role}")]
    public async Task<IActionResult> GetByRole(string role)
    {
        var users = await _mediator.Send(new GetUsersByRoleQuery(role));
        return Ok(users);
    }

    /// <summary>
    /// Retrieves a single user by id; available to any authenticated user.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var user = await _mediator.Send(new GetUserQuery(id));
        return user == null ? NotFound() : Ok(user);
    }

    /// <summary>
    /// Updates an existing user; restricted to admins.
    /// </summary>
    // Mutations stay admin-only.
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest request)
    {
        var user = await _mediator.Send(new UpdateUserCommand(id, request));
        return user == null ? NotFound() : Ok(user);
    }

    /// <summary>
    /// Deletes a user by id; restricted to admins.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _mediator.Send(new DeleteUserCommand(id));
        return deleted ? NoContent() : NotFound();
    }
}
