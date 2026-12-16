// <copyright file="DscrLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>A line of the DSCR detail: a debt service component or a month of operating flows.</summary>
public sealed record DscrLineDto
{
    /// <summary>Gets the day (the first of the month for operating flows).</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets operating_inflow, operating_outflow, principal or interest.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the forecast category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the label.</summary>
    public string? LabelKey { get; init; }

    /// <summary>Gets the free label.</summary>
    public string? Label { get; init; }

    /// <summary>Gets the reliability tier.</summary>
    public string Tier { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public string Amount { get; init; } = string.Empty;
}
