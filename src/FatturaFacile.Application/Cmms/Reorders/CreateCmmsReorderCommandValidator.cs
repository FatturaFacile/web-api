// <copyright file="CreateCmmsReorderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Validates <see cref="CreateCmmsReorderCommand"/>.</summary>
public sealed class CreateCmmsReorderCommandValidator : AbstractValidator<CreateCmmsReorderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCmmsReorderCommandValidator"/> class.</summary>
    public CreateCmmsReorderCommandValidator()
    {
        _ = RuleFor(x => x.SparePartId).NotNull().WithMessage("The spare part field is required.").OverridePropertyName("spare_part_id");
        _ = RuleFor(x => x.Quantity)
            .NotNull().WithMessage("The quantity field is required.")
            .GreaterThan(0m).WithMessage("The quantity field must be greater than 0.")
            .LessThanOrEqualTo(1_000_000_000m).WithMessage("The quantity field is too large.")
            .OverridePropertyName("quantity");
        _ = RuleFor(x => x.Notes).MaximumLength(2000).WithMessage("The notes field must not be greater than 2000 characters.").OverridePropertyName("notes");
    }
}
