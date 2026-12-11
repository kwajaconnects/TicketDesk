using FluentValidation;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Validators;

/// <summary>Checks the shape of login credentials before authentication is attempted.</summary>
public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    /// <summary>Registers the email and password format rules.</summary>
    public LoginRequestValidator()
    {
        RuleFor(x => x.email).NotEmpty().EmailAddress().MaximumLength(200);
        // Account lookup and password verification belong to the auth service, not to input validation.
        RuleFor(x => x.password).NotEmpty().MaximumLength(200);
    }
}
