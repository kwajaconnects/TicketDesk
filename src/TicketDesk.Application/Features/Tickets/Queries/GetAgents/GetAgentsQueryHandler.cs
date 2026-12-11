using MediatR;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Tickets.Queries.GetAgents;

/// <summary>
/// Handles agent lookup. Only active users with the Agent role are returned, so inactive agents cannot be assigned.
/// </summary>
public class GetAgentsQueryHandler : IRequestHandler<GetAgentsQuery, List<UserDto>>
{
    private readonly IUserService _userService;

    /// <summary>Initializes the handler with the user service.</summary>
    public GetAgentsQueryHandler(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Returns the active agents available for ticket assignment.
    /// </summary>
    public Task<List<UserDto>> Handle(GetAgentsQuery request, CancellationToken cancellationToken) =>
        _userService.GetAgentsAsync();
}
