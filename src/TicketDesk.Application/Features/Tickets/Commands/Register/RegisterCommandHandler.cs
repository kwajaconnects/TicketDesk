using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Tickets.Commands.Register;

/// <summary>
/// Handles registration. Duplicate emails are rejected and an unrecognized role falls back to Customer before the account is created.
/// </summary>
public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IAuthService _authService;

    /// <summary>Initializes the handler with the authentication service.</summary>
    public RegisterCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registers the user and returns an authentication token with the new user's details.
    /// </summary>
    public Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken) =>
        _authService.RegisterAsync(request.Request);
}
