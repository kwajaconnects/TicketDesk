using FluentValidation;
using TicketDesk.Application.Features.Categories.Commands.CreateCategory;
using TicketDesk.Application.Features.Categories.Commands.UpdateCategory;
using TicketDesk.Application.Features.Tickets.Commands.AssignTicket;
using TicketDesk.Application.Features.Tickets.Commands.CreateTicket;
using TicketDesk.Application.Features.Tickets.Commands.Login;
using TicketDesk.Application.Features.Tickets.Commands.Register;
using TicketDesk.Application.Features.Tickets.Commands.UpdateTicket;
using TicketDesk.Application.Features.Tickets.Commands.UpdateTicketComments;
using TicketDesk.Application.Features.Tickets.Commands.UpdateTicketStatus;
using TicketDesk.Application.Features.Users.Commands.UpdateProfile;
using TicketDesk.Application.Features.Users.Commands.UpdateUser;

namespace TicketDesk.Application.Validators;

// MediatR validates the request passed to Send(), i.e. the command,
// so each command delegates validation of its payload to the DTO validator.
/// <summary>Validates a registration command by delegating to the request DTO validator.</summary>
public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    /// <summary>Attaches the DTO validator to the command's payload.</summary>
    public RegisterCommandValidator() => RuleFor(x => x.Request).SetValidator(new RegisterRequestValidator());
}

/// <summary>Validates a login command by delegating to the request DTO validator.</summary>
public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    /// <summary>Attaches the DTO validator to the command's payload.</summary>
    public LoginCommandValidator() => RuleFor(x => x.Request).SetValidator(new LoginRequestValidator());
}

/// <summary>Validates a ticket-creation command by delegating to the request DTO validator.</summary>
public class CreateTicketCommandValidator : AbstractValidator<CreateTicketCommand>
{
    /// <summary>Attaches the DTO validator to the command's payload.</summary>
    public CreateTicketCommandValidator() => RuleFor(x => x.Request).SetValidator(new CreateTicketRequestValidator());
}

/// <summary>Validates a ticket-update command by delegating to the request DTO validator.</summary>
public class UpdateTicketCommandValidator : AbstractValidator<UpdateTicketCommand>
{
    /// <summary>Attaches the DTO validator to the command's payload.</summary>
    public UpdateTicketCommandValidator() => RuleFor(x => x.Request).SetValidator(new UpdateTicketRequestValidator());
}

/// <summary>Validates a status-change command by delegating to the request DTO validator.</summary>
public class UpdateTicketStatusCommandValidator : AbstractValidator<UpdateTicketStatusCommand>
{
    /// <summary>Attaches the DTO validator to the command's payload.</summary>
    public UpdateTicketStatusCommandValidator() => RuleFor(x => x.Request).SetValidator(new UpdateTicketStatusRequestValidator());
}

/// <summary>Validates an assignment command by delegating to the request DTO validator.</summary>
public class AssignTicketCommandValidator : AbstractValidator<AssignTicketCommand>
{
    /// <summary>Attaches the DTO validator to the command's payload.</summary>
    public AssignTicketCommandValidator() => RuleFor(x => x.Request).SetValidator(new AssignTicketRequestValidator());
}

/// <summary>Validates a comments-update command by delegating to the request DTO validator.</summary>
public class UpdateTicketCommentsCommandValidator : AbstractValidator<UpdateTicketCommentsCommand>
{
    /// <summary>Attaches the DTO validator to the command's payload.</summary>
    public UpdateTicketCommentsCommandValidator() => RuleFor(x => x.Request).SetValidator(new UpdateTicketCommentsRequestValidator());
}

/// <summary>Validates a category-creation command by delegating to the request DTO validator.</summary>
public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    /// <summary>Attaches the DTO validator to the command's payload.</summary>
    public CreateCategoryCommandValidator() => RuleFor(x => x.Request).SetValidator(new CreateCategoryRequestValidator());
}

/// <summary>Validates a category-update command by delegating to the request DTO validator.</summary>
public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    /// <summary>Attaches the DTO validator to the command's payload.</summary>
    public UpdateCategoryCommandValidator() => RuleFor(x => x.Request).SetValidator(new UpdateCategoryRequestValidator());
}

/// <summary>Validates an administrative user-update command via its request DTO validator.</summary>
public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    /// <summary>Attaches the DTO validator to the lowercase payload property of the command.</summary>
    public UpdateUserCommandValidator() => RuleFor(x => x.request).SetValidator(new UpdateUserRequestValidator());
}

/// <summary>Validates a self-service profile command via its request DTO validator.</summary>
public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    /// <summary>Attaches the DTO validator to the lowercase payload property of the command.</summary>
    public UpdateProfileCommandValidator() => RuleFor(x => x.request).SetValidator(new UpdateProfileRequestValidator());
}
