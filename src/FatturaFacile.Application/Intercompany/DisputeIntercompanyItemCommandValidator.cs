// <copyright file="DisputeIntercompanyItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="DisputeIntercompanyItemCommand"/>.
/// </summary>
public sealed class DisputeIntercompanyItemCommandValidator : AbstractValidator<DisputeIntercompanyItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DisputeIntercompanyItemCommandValidator"/> class.
    /// </summary>
    public DisputeIntercompanyItemCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("The reason field is required.")
            .Must(v => string.IsNullOrWhiteSpace(v) || v.Trim().Length is >= 5 and <= 500).WithMessage("The reason field must be between 5 and 500 characters.")
            .OverridePropertyName("reason");
    }
}
