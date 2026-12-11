using FluentValidation;
using TicketDesk.Application.DTOs;
using TicketDesk.Domain.Enums;

namespace TicketDesk.Application.Validators;

/// <summary>Validates the editable fields of an existing ticket.</summary>
public class UpdateTicketRequestValidator : AbstractValidator<UpdateTicketRequest>
{
    /// <summary>Registers the update-time field rules.</summary>
    public UpdateTicketRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.CategoryId).NotEmpty();
        // Accept case-insensitive enum names so clients can send friendly string values.
        RuleFor(x => x.Priority)
            .NotEmpty()
            .Must(p => Enum.TryParse<TicketPriority>(p, ignoreCase: true, out _))
            .WithMessage("Priority must be Low, Medium, High, or Critical.");
    }
}
