// <copyright file="IndicatorPairDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The indicators of the baseline and of the scenario.</summary>
public sealed record IndicatorPairDto
{
    /// <summary>Gets the baseline.</summary>
    public required IndicatorsDto Baseline { get; init; }

    /// <summary>Gets the scenario, null without a scenario.</summary>
    public IndicatorsDto? Scenario { get; init; }
}
