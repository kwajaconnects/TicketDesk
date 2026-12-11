using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Features.Tickets.Commands.Login;
using TicketDesk.Application.Features.Tickets.Commands.Register;

namespace TicketDesk.Api.Controllers;

/// <summary>
/// Provides authentication endpoints for registration, login, and reading the current user's identity.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the AuthController class.
    /// </summary>
    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Registers a new user account; accessible without authentication.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _mediator.Send(new RegisterCommand(request));
        return Ok(result);
    }

    /// <summary>
    /// Authenticates credentials and returns a token; accessible without authentication.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _mediator.Send(new LoginCommand(request));
        return Ok(result);
    }

    /// <summary>
    /// Returns the authenticated user's id, role, email, and name from their claims.
    /// </summary>
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            // NameIdentifier is the claim that carries the authenticated user's id.
            userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
            userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value,
            email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,
            name = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
        });
    }
}
