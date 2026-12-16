// <copyright file="HorizonSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The summary of one horizon (30, 60, 90 or 180 days).</summary>
public sealed record HorizonSummaryDto
{
    /// <summary>Gets the length of the horizon.</summary>
    public int Days { get; init; }

    /// <summary>Gets the last day of the horizon.</summary>
    public string Until { get; init; } = string.Empty;

    /// <summary>Gets the inflows.</summary>
    public string Inflows { get; init; } = string.Empty;

    /// <summary>Gets the outflows.</summary>
    public string Outflows { get; init; } = string.Empty;

    /// <summary>Gets the net flow.</summary>
    public string Net { get; init; } = string.Empty;

    /// <summary>Gets the closing balance.</summary>
    public string ClosingBalance { get; init; } = string.Empty;

    /// <summary>Gets the lowest balance.</summary>
    public string MinBalance { get; init; } = string.Empty;

    /// <summary>Gets the day of the lowest balance.</summary>
    public string MinDate { get; init; } = string.Empty;

    /// <summary>Gets the flows by reliability tier.</summary>
    public IReadOnlyDictionary<string, TierAmountsDto> Tiers { get; init; } = new Dictionary<string, TierAmountsDto>(StringComparer.Ordinal);
}
