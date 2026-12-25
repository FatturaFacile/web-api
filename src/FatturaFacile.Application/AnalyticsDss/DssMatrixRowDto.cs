// <copyright file="DssMatrixRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>One row of the profitability matrix.</summary>
public sealed record DssMatrixRowDto
{
    /// <summary>Gets the entity key.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the entity name.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the rank by net operating profit.</summary>
    public int Rank { get; init; }

    /// <summary>Gets the revenue before discounts.</summary>
    public decimal GrossRevenue { get; init; }

    /// <summary>Gets the discounts.</summary>
    public decimal Discounts { get; init; }

    /// <summary>Gets the net revenue.</summary>
    public decimal NetRevenue { get; init; }

    /// <summary>Gets the cost of goods sold.</summary>
    public decimal Cogs { get; init; }

    /// <summary>Gets the gross margin.</summary>
    public decimal GrossMargin { get; init; }

    /// <summary>Gets the gross margin percentage.</summary>
    public decimal GrossMarginPct { get; init; }

    /// <summary>Gets the contribution margin I.</summary>
    [JsonPropertyName("contribution_margin_1")]
    public decimal ContributionMarginOne { get; init; }

    /// <summary>Gets the contribution margin II.</summary>
    [JsonPropertyName("contribution_margin_2")]
    public decimal ContributionMarginTwo { get; init; }

    /// <summary>Gets the earnings before interest, tax, depreciation and amortization.</summary>
    public decimal Ebitda { get; init; }

    /// <summary>Gets the cost of capital tied up by late payment.</summary>
    public decimal PaymentDelayCost { get; init; }

    /// <summary>Gets the net operating profit.</summary>
    public decimal NetOperatingProfit { get; init; }

    /// <summary>Gets the net margin percentage.</summary>
    public decimal NetMarginPct { get; init; }

    /// <summary>Gets a value indicating whether the entity is within the 80 percent of the profit.</summary>
    public bool InParetoCore { get; init; }

    /// <summary>Gets a value indicating whether the entity loses money.</summary>
    public bool IsValueDestroying { get; init; }
}
