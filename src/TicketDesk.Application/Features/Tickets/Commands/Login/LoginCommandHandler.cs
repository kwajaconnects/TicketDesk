using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Tickets.Commands.Login;

/// <summary>
/// Handles login. Inactive accounts and incorrect credentials are rejected with unauthorized access.
/// </summary>
public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IAuthService _authService;

    /// <summary>Initializes the handler with the authentication service.</summary>
    public LoginCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Authenticates the user and returns a token with their profile details.
    /// </summary>
    public Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken) =>
        _authService.LoginAsync(request.Request);
}
