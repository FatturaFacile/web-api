// <copyright file="CapitalIndicatorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>Net equity against the share capital (CO 725 and Art. 2446, 2447 c.c.).</summary>
public sealed record CapitalIndicatorDto
{
    /// <summary>Gets CH_CO_725 or IT_CC_2446_2447.</summary>
    public string Regime { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the share capital is configured.</summary>
    public bool Configured { get; init; }

    /// <summary>Gets the share capital.</summary>
    public string? ShareCapital { get; init; }

    /// <summary>Gets the legal minimum capital.</summary>
    public string? LegalMinimum { get; init; }

    /// <summary>Gets the net equity.</summary>
    public string NetEquity { get; init; } = string.Empty;

    /// <summary>Gets half of the share capital.</summary>
    public string? HalfCapital { get; init; }

    /// <summary>Gets the equity over the capital, in percent.</summary>
    public string? CoveragePercent { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets override or ledger.</summary>
    public string Source { get; init; } = string.Empty;
}
