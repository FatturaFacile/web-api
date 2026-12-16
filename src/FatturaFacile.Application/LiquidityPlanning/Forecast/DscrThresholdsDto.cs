// <copyright file="DscrThresholdsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The DSCR thresholds.</summary>
public sealed record DscrThresholdsDto
{
    /// <summary>Gets the critical threshold.</summary>
    public string Critical { get; init; } = string.Empty;

    /// <summary>Gets the warning threshold.</summary>
    public string Warning { get; init; } = string.Empty;
}
