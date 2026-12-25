// <copyright file="RunExplorerQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks the shape of an explorer request.</summary>
public sealed class RunExplorerQueryValidator : AbstractValidator<RunExplorerQuery>
{
    /// <summary>Initializes a new instance of the <see cref="RunExplorerQueryValidator"/> class.</summary>
    public RunExplorerQueryValidator()
    {
        _ = RuleFor(q => q.Dataset).NotEmpty().Matches(BiMeasureRules.KeyPattern).OverridePropertyName("dataset");
        _ = RuleFor(q => q.Spec).IsSpec().OverridePropertyName("spec");
        _ = RuleFor(q => q.CalculatedMeasures).AreMeasureKeys().OverridePropertyName("calculated_measures");
    }
}
