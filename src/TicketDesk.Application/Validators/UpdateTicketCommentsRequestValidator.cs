using FluentValidation;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Validators;

/// <summary>Ensures a comment update actually adds or removes something.</summary>
public class UpdateTicketCommentsRequestValidator : AbstractValidator<UpdateTicketCommentsRequest>
{
    /// <summary>Registers the nested-comment and at-least-one-change rules.</summary>
    public UpdateTicketCommentsRequestValidator()
    {
        RuleForEach(x => x.CommentsToAdd)
            .NotNull()
            .SetValidator(new CommentRequestValidator());
        // A no-op patch would still trigger a save, so require at least one change.
        RuleFor(x => x)
            .Must(x => (x.CommentsToAdd?.Count ?? 0) + (x.CommentIdsToRemove?.Count ?? 0) > 0)
            .WithMessage("At least one comment to add or remove is required.");
    }
}
