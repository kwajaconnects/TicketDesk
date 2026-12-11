using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Tickets.Commands.Login;

/// <summary>
/// Requests authentication with email and password. Returns an authentication response with a token on success.
/// </summary>
/// <param name="Request">Login email and password.</param>
public record LoginCommand(LoginRequest Request) : IRequest<AuthResponse>;
