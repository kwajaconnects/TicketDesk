using FluentValidation;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Validators;

/// <summary>
/// Ensures an assignment request names an agent before it reaches the handler.
/// </summary>
public class AssignTicketRequestValidator : AbstractValidator<AssignTicketRequest>
{
    /// <summary>Registers the rule applied to the request.</summary>
    public AssignTicketRequestValidator()
    {
        RuleFor(x => x.AgentId).NotEmpty();
    }
}
