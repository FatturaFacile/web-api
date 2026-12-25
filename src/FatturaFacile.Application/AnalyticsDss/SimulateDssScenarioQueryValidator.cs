// <copyright file="SimulateDssScenarioQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Validates <see cref="SimulateDssScenarioQuery"/>.</summary>
public sealed class SimulateDssScenarioQueryValidator : AbstractValidator<SimulateDssScenarioQuery>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateDssScenarioQueryValidator"/> class.</summary>
    /// <param name="filter">The filter validator.</param>
    public SimulateDssScenarioQueryValidator(DssFilterInputValidator filter)
    {
        _ = RuleFor(q => q.Filter).SetValidator(filter).OverridePropertyName(string.Empty);
        _ = RuleFor(q => q.Scenario).NotNull().OverridePropertyName("scenario").WithMessage("The scenario field is required.");
        Range(q => q.Scenario!.PricePct, "scenario.price_pct", -100m, 500m);
        Range(q => q.Scenario!.CogsPct, "scenario.cogs_pct", -100m, 500m);
        Range(q => q.Scenario!.OpexPct, "scenario.opex_pct", -100m, 500m);
        Range(q => q.Scenario!.DsoDaysDelta, "scenario.dso_days_delta", -365m, 365m);
        Range(q => q.Scenario!.FxShiftPct, "scenario.fx_shift_pct", -50m, 50m);
        Range(q => q.Scenario!.FteDelta, "scenario.fte_delta", -1000m, 1000m);
    }

    private void Range(System.Linq.Expressions.Expression<Func<SimulateDssScenarioQuery, decimal?>> selector, string key, decimal minimum, decimal maximum)
    {
        var message = string.Create(CultureInfo.InvariantCulture, $"The {key.Replace('_', ' ')} field must be between {minimum} and {maximum}.");
        _ = When(q => q.Scenario is not null, () => RuleFor(selector)
            .InclusiveBetween(minimum, maximum)
            .OverridePropertyName(key)
            .WithMessage(message));
    }
}
