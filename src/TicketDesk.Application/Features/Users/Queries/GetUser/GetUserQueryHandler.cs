using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Users.Queries.GetUser;

/// <summary>
/// Handles single-user retrieval. Returns null when the id does not match an account, active or not.
/// </summary>
public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto?>
{
    private readonly IUserService _userService;

    /// <summary>Initializes the handler with the user service.</summary>
    public GetUserQueryHandler(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Returns the requested user, or null when not found.
    /// </summary>
    public Task<UserDto?> Handle(GetUserQuery request, CancellationToken cancellationToken) =>
        _userService.GetByIdAsync(request.id);
}
