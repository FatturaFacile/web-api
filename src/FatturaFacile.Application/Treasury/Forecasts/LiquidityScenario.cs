// <copyright file="LiquidityScenario.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// The assumptions of a scenario of the liquidity forecast.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="CollectionDelayDays">The days the collections are delayed by.</param>
/// <param name="DisbursementAccelerationDays">The days the payments are brought forward by.</param>
/// <param name="SalesGrowthFactor">The factor the expected inflows are multiplied by.</param>
public sealed record LiquidityScenario(string Code, string Name, int CollectionDelayDays, int DisbursementAccelerationDays, decimal SalesGrowthFactor)
{
    /// <summary>Gets the assumptions of the implicit baseline: nothing changes.</summary>
    /// <param name="code">The code to give it.</param>
    /// <returns>The scenario.</returns>
    public static LiquidityScenario Baseline(string code = ForecastScenario.BaselineCode) => new(code, ForecastScenario.BaselineName, 0, 0, 1m);

    /// <summary>Builds the scenario of a stored one.</summary>
    /// <param name="scenario">The stored scenario.</param>
    /// <returns>The scenario.</returns>
    public static LiquidityScenario Of(ForecastScenario scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        return new LiquidityScenario(scenario.Code, scenario.Name, scenario.CollectionDelayDays, scenario.DisbursementAccelerationDays, scenario.SalesGrowthFactor);
    }
}
