// <copyright file="UpdateCalculatedMeasureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks the sent fields of a calculated measure.</summary>
public sealed class UpdateCalculatedMeasureCommandValidator : AbstractValidator<UpdateCalculatedMeasureCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCalculatedMeasureCommandValidator"/> class.</summary>
    public UpdateCalculatedMeasureCommandValidator()
    {
        _ = When(c => c.Label.HasValue, () => RuleFor(c => c.Label.Value).NotEmpty().MaximumLength(120).OverridePropertyName("label"));
        _ = When(c => c.Formula.HasValue, () => RuleFor(c => c.Formula.Value).NotEmpty().MaximumLength(500).OverridePropertyName("formula"));
        _ = When(c => c.Unit.HasValue, () => RuleFor(c => c.Unit.Value)
            .Must(u => u is not null && BiMeasureRules.Units.Contains(u, StringComparer.Ordinal))
            .WithMessage("The selected unit is invalid.")
            .OverridePropertyName("unit"));
        _ = When(c => c.Scale.HasValue, () => RuleFor(c => c.Scale.Value)
            .NotNull()
            .InclusiveBetween(0, BiMeasureRules.MaxScale)
            .OverridePropertyName("scale"));
    }
}
