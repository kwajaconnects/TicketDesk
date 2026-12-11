using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Users.Queries.GetUsersByRole;

/// <summary>
/// Handles role-based user lookup. Unknown role names are rejected rather than returning an empty list.
/// </summary>
public class GetUsersByRoleQueryHandler : IRequestHandler<GetUsersByRoleQuery, List<UserDto>>
{
    private readonly IUserService _userService;

    /// <summary>Initializes the handler with the user service.</summary>
    public GetUsersByRoleQueryHandler(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Returns users whose role matches the requested value.
    /// </summary>
    public Task<List<UserDto>> Handle(GetUsersByRoleQuery request, CancellationToken cancellationToken) =>
        _userService.GetByRoleAsync(request.role);
}
