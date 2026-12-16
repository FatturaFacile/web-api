// <copyright file="LiquidityIndicatorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The liquidity of the projection.</summary>
public sealed record LiquidityIndicatorDto
{
    /// <summary>Gets the minimum liquidity of the settings.</summary>
    public string MinimumBalance { get; init; } = string.Empty;

    /// <summary>Gets the days until the balance turns negative.</summary>
    public int? RunwayDays { get; init; }

    /// <summary>Gets the first negative day.</summary>
    public string? FirstNegativeDate { get; init; }

    /// <summary>Gets the lowest balance.</summary>
    public string? LowestBalance { get; init; }

    /// <summary>Gets ok, watch or negative.</summary>
    public string Status { get; init; } = string.Empty;
}
