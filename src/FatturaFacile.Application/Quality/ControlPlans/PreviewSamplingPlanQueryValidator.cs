// <copyright file="PreviewSamplingPlanQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Validates <see cref="PreviewSamplingPlanQuery"/>.</summary>
public sealed class PreviewSamplingPlanQueryValidator : AbstractValidator<PreviewSamplingPlanQuery>
{
    private const int MaxLotSize = 100_000_000;

    /// <summary>Initializes a new instance of the <see cref="PreviewSamplingPlanQueryValidator"/> class.</summary>
    public PreviewSamplingPlanQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (query.LotSize is not (>= 1 and <= MaxLotSize))
            {
                ContractRules.Add(failures, "lot_size", "The lot size field must be between 1 and 100000000.");
            }

            if (query.Aql is not { } aql || !AqlSamplingPlan.Series.Contains(aql))
            {
                ContractRules.Add(failures, "aql", "The selected aql is invalid.");
            }

            if (query.Level is { } level && !QualityInspectionVocabulary.InspectionLevels.Contains(level, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "level", "The selected level is invalid.");
            }
        });
    }
}
