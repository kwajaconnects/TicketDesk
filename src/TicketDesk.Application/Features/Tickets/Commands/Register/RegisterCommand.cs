using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Tickets.Commands.Register;

/// <summary>
/// Requests creation of a new user account. Returns an authentication response with a token for the new user.
/// </summary>
/// <param name="Request">Name, email, password and requested role; unrecognized roles fall back to Customer.</param>
public record RegisterCommand(RegisterRequest Request) : IRequest<AuthResponse>;
