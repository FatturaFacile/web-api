// <copyright file="HorizonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>A horizon for the baseline and, when a scenario is active, for the scenario.</summary>
public sealed record HorizonDto
{
    /// <summary>Gets the length of the horizon.</summary>
    public int Days { get; init; }

    /// <summary>Gets the baseline summary.</summary>
    public required HorizonSummaryDto Baseline { get; init; }

    /// <summary>Gets the scenario summary, or null without a scenario.</summary>
    public HorizonSummaryDto? Scenario { get; init; }
}
