// <copyright file="CreateCalculatedMeasureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks a new calculated measure.</summary>
public sealed class CreateCalculatedMeasureCommandValidator : AbstractValidator<CreateCalculatedMeasureCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCalculatedMeasureCommandValidator"/> class.</summary>
    public CreateCalculatedMeasureCommandValidator()
    {
        _ = RuleFor(c => c.Dataset).NotEmpty().Matches(BiMeasureRules.KeyPattern).OverridePropertyName("dataset");
        _ = RuleFor(c => c.Key).NotEmpty().Matches(BiMeasureRules.KeyPattern).OverridePropertyName("key");
        _ = RuleFor(c => c.Label).NotEmpty().MaximumLength(120).OverridePropertyName("label");
        _ = RuleFor(c => c.Formula).NotEmpty().MaximumLength(500).OverridePropertyName("formula");
        _ = RuleFor(c => c.Unit)
            .Must(u => u is null || BiMeasureRules.Units.Contains(u, StringComparer.Ordinal))
            .WithMessage("The selected unit is invalid.")
            .OverridePropertyName("unit");
        _ = RuleFor(c => c.Scale).InclusiveBetween(0, BiMeasureRules.MaxScale).OverridePropertyName("scale");
    }
}
