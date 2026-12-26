// <copyright file="CreateSavedQueryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks a new saved query.</summary>
public sealed class CreateSavedQueryCommandValidator : AbstractValidator<CreateSavedQueryCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateSavedQueryCommandValidator"/> class.</summary>
    public CreateSavedQueryCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(160).OverridePropertyName("name");
        _ = RuleFor(c => c.Description).MaximumLength(2000).OverridePropertyName("description");
        _ = RuleFor(c => c.Dataset).NotEmpty().Matches(BiMeasureRules.KeyPattern).OverridePropertyName("dataset");
        _ = RuleFor(c => c.Spec).IsSpec().OverridePropertyName("spec");
        _ = RuleFor(c => c.CalculatedMeasures).AreMeasureKeys().OverridePropertyName("calculated_measures");
        _ = RuleFor(c => c.Visibility)
            .Must(v => v is null || BiQueryRules.IsVisibility(v))
            .WithMessage("The selected visibility is invalid.")
            .OverridePropertyName("visibility");
        _ = RuleFor(c => c.SnapshotFrequency)
            .Must(BiQueryRules.IsFrequency)
            .WithMessage("The selected snapshot frequency is invalid.")
            .OverridePropertyName("snapshot_frequency");
    }
}
