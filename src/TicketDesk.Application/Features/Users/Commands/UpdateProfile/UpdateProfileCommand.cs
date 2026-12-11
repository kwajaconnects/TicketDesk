using MediatR;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Features.Users.Commands.UpdateProfile;

/// <summary>
/// Requests a self-service profile update. Returns the updated user, or null when not found.
/// </summary>
/// <param name="userId">Id of the user updating their own profile.</param>
/// <param name="request">Optional name, email and password fields; role and active state cannot be changed.</param>
public record UpdateProfileCommand(Guid userId, UpdateProfileRequest request) : IRequest<UserDto?>;
