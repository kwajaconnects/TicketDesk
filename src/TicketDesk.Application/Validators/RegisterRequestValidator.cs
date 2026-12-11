using FluentValidation;
using TicketDesk.Application.DTOs;
using TicketDesk.Domain.Enums;

namespace TicketDesk.Application.Validators;

/// <summary>Validates registration details, including the optional requested role.</summary>
public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    /// <summary>Registers the account field rules.</summary>
    public RegisterRequestValidator()
    {
        RuleFor(x => x.name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.password).NotEmpty().MinimumLength(8).MaximumLength(200);
        // Role may be omitted at sign-up; the auth service falls back to Customer for unknown values.
        RuleFor(x => x.role)
            .Must(r => string.IsNullOrWhiteSpace(r) || Enum.TryParse<UserRole>(r, ignoreCase: true, out _))
            .WithMessage("Role must be Customer, Agent, or Admin.");
    }
}
