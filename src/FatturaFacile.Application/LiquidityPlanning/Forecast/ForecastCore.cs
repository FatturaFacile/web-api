// <copyright file="ForecastCore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LiquidityPlanning;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The computation behind the overview, without presentation: the alert evaluation reads the baseline of it.</summary>
/// <param name="Start">The first day.</param>
/// <param name="Currency">The currency of the forecast.</param>
/// <param name="Settings">The settings in force.</param>
/// <param name="Opening">The cash on the first day.</param>
/// <param name="Baseline">The baseline projection.</param>
/// <param name="BaselineIndicators">The baseline indicators.</param>
/// <param name="Scenario">The scenario projection, if a scenario is active.</param>
/// <param name="ScenarioIndicators">The scenario indicators, if a scenario is active.</param>
public sealed record ForecastCore(
    DateOnly Start,
    string Currency,
    LiquiditySettings Settings,
    OpeningCash Opening,
    Projection Baseline,
    IndicatorsDto BaselineIndicators,
    Projection? Scenario,
    IndicatorsDto? ScenarioIndicators);
