using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Users.Queries.GetUsers;

/// <summary>
/// Handles user listing. All accounts are returned, including deactivated ones.
/// </summary>
public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<UserDto>>
{
    private readonly IUserService _userService;

    /// <summary>Initializes the handler with the user service.</summary>
    public GetUsersQueryHandler(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Returns the list of users ordered by name.
    /// </summary>
    public Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken) =>
        _userService.GetAllAsync();
}
