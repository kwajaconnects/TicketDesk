using MediatR;
using TicketDesk.Application.Interfaces;

namespace TicketDesk.Application.Features.Users.Commands.DeleteUser;

/// <summary>
/// Handles user deletion as a soft delete. The account is deactivated so historical tickets and comments remain intact.
/// </summary>
public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IUserService _userService;

    /// <summary>Initializes the handler with the user service.</summary>
    public DeleteUserCommandHandler(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Deactivates the user and reports whether the account existed.
    /// </summary>
    public Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken) =>
        // Soft delete: the row is kept so ticket and comment history is preserved.
        _userService.DeleteAsync(request.id);
}
