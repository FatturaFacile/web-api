// <copyright file="DecideOnboardingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of a decision.</summary>
public sealed class DecideOnboardingCommandValidator : AbstractValidator<DecideOnboardingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideOnboardingCommandValidator"/> class.</summary>
    public DecideOnboardingCommandValidator()
    {
        _ = RuleFor(c => c.Decision).NotEmpty().Must(d => string.Equals(d, "approve", StringComparison.Ordinal) || string.Equals(d, "reject", StringComparison.Ordinal)).OverridePropertyName("decision");
        _ = RuleFor(c => c.Notes).NotEmpty().When(c => string.Equals(c.Decision, "reject", StringComparison.Ordinal)).OverridePropertyName("notes");
        _ = RuleFor(c => c.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
