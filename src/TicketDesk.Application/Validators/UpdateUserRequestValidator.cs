using FluentValidation;
using TicketDesk.Application.DTOs;
using TicketDesk.Domain.Enums;

namespace TicketDesk.Application.Validators;

/// <summary>Validates the fields of an administrative user update.</summary>
public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    /// <summary>Registers the update-time field rules.</summary>
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.email).NotEmpty().EmailAddress().MaximumLength(200);
        // The role is required here, unlike at registration where it is optional.
        RuleFor(x => x.role)
            .Must(r => Enum.TryParse<UserRole>(r, ignoreCase: true, out _))
            .WithMessage("Role must be Customer, Agent, or Admin.");
    }
}
