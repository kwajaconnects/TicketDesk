using FluentValidation;
using TicketDesk.Application.DTOs;
using TicketDesk.Domain.Enums;

namespace TicketDesk.Application.Validators;

/// <summary>Validates a requested status transition and its optional audit note.</summary>
public class UpdateTicketStatusRequestValidator : AbstractValidator<UpdateTicketStatusRequest>
{
    /// <summary>Registers the status and note rules.</summary>
    public UpdateTicketStatusRequestValidator()
    {
        // Accept case-insensitive enum names so clients can send friendly string values.
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => Enum.TryParse<TicketStatus>(s, ignoreCase: true, out _))
            .WithMessage("Status must be Open, Assigned, Resolved, or Closed.");
        // A note is optional, so check its length only when one is provided.
        RuleFor(x => x.Note).MaximumLength(500).When(x => x.Note != null);
    }
}
