using FluentValidation;
using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Validators;

/// <summary>Validates the name and optional description of a new category.</summary>
public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
{
    /// <summary>Registers the create-time field rules.</summary>
    public CreateCategoryRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        // The description is optional, so its length rule applies only when a value is supplied.
        RuleFor(x => x.Description).MaximumLength(500).When(x => x.Description != null);
    }
}

/// <summary>Validates the editable fields of a category update.</summary>
public class UpdateCategoryRequestValidator : AbstractValidator<UpdateCategoryRequest>
{
    /// <summary>Registers the update-time field rules.</summary>
    public UpdateCategoryRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        // A null description leaves the existing one unchanged.
        RuleFor(x => x.Description).MaximumLength(500).When(x => x.Description != null);
    }
}
