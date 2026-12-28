// <copyright file="DssWhalePointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>A point of the whale curve.</summary>
public sealed record DssWhalePointDto
{
    /// <summary>Gets the rank.</summary>
    public int Rank { get; init; }

    /// <summary>Gets the entity key.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the entity name.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the net operating profit.</summary>
    public decimal NetOperatingProfit { get; init; }

    /// <summary>Gets the cumulative profit.</summary>
    public decimal CumulativeProfit { get; init; }

    /// <summary>Gets the cumulative profit over the total.</summary>
    public decimal CumulativeProfitPct { get; init; }

    /// <summary>Gets the cumulative revenue over the total.</summary>
    public decimal CumulativeRevenuePct { get; init; }

    /// <summary>Gets the share of entities.</summary>
    public decimal EntityPct { get; init; }
}
