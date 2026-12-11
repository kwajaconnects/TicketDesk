using FluentValidation;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Validators;

/// <summary>Checks that a comment has text and stays within the allowed length.</summary>
public class CommentRequestValidator : AbstractValidator<CommentRequest>
{
    /// <summary>Registers the rule applied to the comment body.</summary>
    public CommentRequestValidator()
    {
        RuleFor(x => x.Body).NotEmpty().MaximumLength(2000);
    }
}
