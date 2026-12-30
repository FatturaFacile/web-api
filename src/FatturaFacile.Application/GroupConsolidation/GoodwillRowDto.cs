// <copyright file="GoodwillRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>One year of a goodwill schedule.</summary>
public sealed record GoodwillRowDto
{
    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the opening value.</summary>
    public string Opening { get; init; } = string.Empty;

    /// <summary>Gets the amortization.</summary>
    public string Amortization { get; init; } = string.Empty;

    /// <summary>Gets the write-down.</summary>
    public string Impairment { get; init; } = string.Empty;

    /// <summary>Gets the accumulated amortization.</summary>
    public string AccumulatedAmortization { get; init; } = string.Empty;

    /// <summary>Gets the net book value.</summary>
    public string NetBookValue { get; init; } = string.Empty;

    /// <summary>Gets why it was written down.</summary>
    public string? ImpairmentReason { get; init; }
}
