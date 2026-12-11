using FluentValidation;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Validators;

/// <summary>Requires at least one self-service field and guards the password-change flow.</summary>
public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    /// <summary>Registers the presence, format and password-change rules.</summary>
    public UpdateProfileRequestValidator()
    {
        // Reject an empty patch so a no-op request cannot be reported as a successful update.
        RuleFor(x => x)
            .Must(x => x.name is not null || x.email is not null || x.password is not null)
            .WithMessage("At least one of name, email, or password must be supplied.");

        // Only check fields the caller supplied; omitted fields mean "leave unchanged".
        When(x => x.name is not null, () =>
            RuleFor(x => x.name).NotEmpty().MaximumLength(200));

        When(x => x.email is not null, () =>
            RuleFor(x => x.email).NotEmpty().EmailAddress().MaximumLength(200));

        // A new password must be accompanied by the current one to prevent unauthorized changes.
        When(x => x.password is not null, () =>
        {
            RuleFor(x => x.password).NotEmpty().MinimumLength(6).MaximumLength(200);
            RuleFor(x => x.currentPassword).NotEmpty()
                .WithMessage("currentPassword is required when changing your password.");
        });
    }
}
