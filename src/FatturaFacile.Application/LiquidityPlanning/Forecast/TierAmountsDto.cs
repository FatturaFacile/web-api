// <copyright file="TierAmountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The inflows and outflows of one reliability tier.</summary>
public sealed record TierAmountsDto
{
    /// <summary>Gets the inflows.</summary>
    public string Inflows { get; init; } = string.Empty;

    /// <summary>Gets the outflows.</summary>
    public string Outflows { get; init; } = string.Empty;
}
