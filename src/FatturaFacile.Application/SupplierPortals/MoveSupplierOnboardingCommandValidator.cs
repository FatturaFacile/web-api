// <copyright file="MoveSupplierOnboardingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="MoveSupplierOnboardingCommand"/>.</summary>
public sealed class MoveSupplierOnboardingCommandValidator : AbstractValidator<MoveSupplierOnboardingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MoveSupplierOnboardingCommandValidator"/> class.</summary>
    public MoveSupplierOnboardingCommandValidator()
    {
        _ = RuleFor(c => c.Reason).NotEmpty().When(c => string.Equals(c.Action, "reject", StringComparison.Ordinal) || string.Equals(c.Action, "block", StringComparison.Ordinal));
        _ = RuleFor(c => c.Reason).MaximumLength(2000);
        _ = RuleFor(c => c.Notes).MaximumLength(2000);
    }
}
