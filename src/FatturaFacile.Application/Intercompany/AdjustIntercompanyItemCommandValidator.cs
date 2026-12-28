// <copyright file="AdjustIntercompanyItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="AdjustIntercompanyItemCommand"/>.
/// </summary>
public sealed class AdjustIntercompanyItemCommandValidator : AbstractValidator<AdjustIntercompanyItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdjustIntercompanyItemCommandValidator"/> class.
    /// </summary>
    public AdjustIntercompanyItemCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("The reason field is required.")
            .Must(v => string.IsNullOrWhiteSpace(v) || v.Trim().Length is >= 5 and <= 500).WithMessage("The reason field must be between 5 and 500 characters.")
            .OverridePropertyName("reason");
        _ = RuleFor(c => c.AdjustmentAmount)
            .NotNull().WithMessage("The adjustment amount field is required.")
            .Must(v => v is null or (>= -1_000_000_000m and <= 1_000_000_000m)).WithMessage("The adjustment amount field must be between -1000000000 and 1000000000.")
            .OverridePropertyName("adjustment_amount");
    }
}
