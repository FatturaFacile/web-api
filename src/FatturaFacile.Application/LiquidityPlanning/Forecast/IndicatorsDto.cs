// <copyright file="IndicatorsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The crisis indicators of one projection.</summary>
public sealed record IndicatorsDto
{
    /// <summary>Gets the DSCR.</summary>
    public required DscrIndicatorDto Dscr { get; init; }

    /// <summary>Gets the capital.</summary>
    public required CapitalIndicatorDto Capital { get; init; }

    /// <summary>Gets the PFN.</summary>
    public required PfnIndicatorDto Pfn { get; init; }

    /// <summary>Gets the liquidity.</summary>
    public required LiquidityIndicatorDto Liquidity { get; init; }
}
