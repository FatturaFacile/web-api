// <copyright file="GetLiquidityForecastQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Computes the liquidity forecast of one currency under the requested scenarios. The values are the raw query strings, so the validator
/// can answer like the Laravel request validation.
/// </summary>
/// <param name="HorizonDays">The days the forecast covers, 90 when left out.</param>
/// <param name="Scenarios">The codes of the scenarios, the baseline when empty.</param>
/// <param name="Currency">The currency, the accounting currency of the tenant when left out.</param>
/// <param name="MinimumBalance">The minimum balance to watch, if any.</param>
public sealed record GetLiquidityForecastQuery(string? HorizonDays, IReadOnlyList<string> Scenarios, string? Currency, string? MinimumBalance) : IQuery<LiquidityForecastDto>
{
    /// <summary>The days a forecast covers when none are asked for.</summary>
    public const int DefaultHorizonDays = 90;

    /// <summary>The most days a forecast can cover.</summary>
    public const int MaxHorizonDays = 730;

    /// <summary>The most scenarios a forecast can compare.</summary>
    public const int MaxScenarios = 5;

    /// <summary>The longest scenario code.</summary>
    public const int MaxScenarioCodeLength = 50;
}
