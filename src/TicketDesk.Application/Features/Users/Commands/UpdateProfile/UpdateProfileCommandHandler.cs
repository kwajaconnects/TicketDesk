using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Users.Commands.UpdateProfile;

/// <summary>
/// Handles self-service profile updates. Role and active state are never changed, and a password change requires the current password to verify.
/// </summary>
public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, UserDto?>
{
    private readonly IUserService _userService;

    /// <summary>Initializes the handler with the user service.</summary>
    public UpdateProfileCommandHandler(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Updates the caller's profile and returns the updated user, or null when not found.
    /// </summary>
    public Task<UserDto?> Handle(UpdateProfileCommand request, CancellationToken cancellationToken) =>
        // Role and IsActive are deliberately excluded from the self-service request.
        _userService.UpdateProfileAsync(request.userId, request.request);
}
