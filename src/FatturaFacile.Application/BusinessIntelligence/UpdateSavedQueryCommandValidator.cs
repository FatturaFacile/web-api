// <copyright file="UpdateSavedQueryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks the sent fields of a saved query.</summary>
public sealed class UpdateSavedQueryCommandValidator : AbstractValidator<UpdateSavedQueryCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateSavedQueryCommandValidator"/> class.</summary>
    public UpdateSavedQueryCommandValidator()
    {
        _ = When(c => c.Name.HasValue, () => RuleFor(c => c.Name.Value).NotEmpty().MaximumLength(160).OverridePropertyName("name"));
        _ = RuleFor(c => c.Description.Value).MaximumLength(2000).OverridePropertyName("description");
        _ = When(c => c.Dataset.HasValue, () => RuleFor(c => c.Dataset.Value).NotEmpty().Matches(BiMeasureRules.KeyPattern).OverridePropertyName("dataset"));
        _ = When(c => c.Spec.HasValue, () => RuleFor(c => c.Spec.Value).IsSpec().OverridePropertyName("spec"));
        _ = RuleFor(c => c.CalculatedMeasures.Value).AreMeasureKeys().OverridePropertyName("calculated_measures");
        _ = When(c => c.Visibility.HasValue, () => RuleFor(c => c.Visibility.Value)
            .Must(BiQueryRules.IsVisibility)
            .WithMessage("The selected visibility is invalid.")
            .OverridePropertyName("visibility"));
        _ = RuleFor(c => c.SnapshotFrequency.Value)
            .Must(BiQueryRules.IsFrequency)
            .WithMessage("The selected snapshot frequency is invalid.")
            .OverridePropertyName("snapshot_frequency");
    }
}
