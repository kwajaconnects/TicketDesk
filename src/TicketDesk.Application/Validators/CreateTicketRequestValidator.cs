using FluentValidation;
using TicketDesk.Application.DTOs;
using TicketDesk.Domain.Enums;

namespace TicketDesk.Application.Validators;

/// <summary>Validates the fields and initial comments of a new ticket.</summary>
public class CreateTicketRequestValidator : AbstractValidator<CreateTicketRequest>
{
    /// <summary>Registers the create-time field and nested-comment rules.</summary>
    public CreateTicketRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.CategoryId).NotEmpty();
        // Accept case-insensitive enum names so clients can send friendly string values.
        RuleFor(x => x.Priority)
            .NotEmpty()
            .Must(p => Enum.TryParse<TicketPriority>(p, ignoreCase: true, out _))
            .WithMessage("Priority must be Low, Medium, High, or Critical.");

        // Comments are optional, but every supplied comment is validated.
        RuleForEach(x => x.Comments)
            .NotNull()
            .SetValidator(new CommentRequestValidator());
    }
}
