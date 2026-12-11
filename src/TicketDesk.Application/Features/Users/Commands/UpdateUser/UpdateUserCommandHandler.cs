using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Users.Commands.UpdateUser;

/// <summary>
/// Handles administrative user updates. The requested role must be a defined role value, otherwise the update fails.
/// </summary>
public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto?>
{
    private readonly IUserService _userService;

    /// <summary>Initializes the handler with the user service.</summary>
    public UpdateUserCommandHandler(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Updates the user's name, email, role and active state, returning null when the user does not exist.
    /// </summary>
    public Task<UserDto?> Handle(UpdateUserCommand request, CancellationToken cancellationToken) =>
        _userService.UpdateAsync(request.id, request.request);
}
