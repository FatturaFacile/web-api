// <copyright file="NegativeBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The first day the projected balance turns negative.</summary>
public sealed record NegativeBalanceDto
{
    /// <summary>Gets the first negative day.</summary>
    public string FirstDate { get; init; } = string.Empty;

    /// <summary>Gets the lowest balance of the horizon.</summary>
    public string MinBalance { get; init; } = string.Empty;

    /// <summary>Gets the day of the lowest balance.</summary>
    public string MinDate { get; init; } = string.Empty;
}
