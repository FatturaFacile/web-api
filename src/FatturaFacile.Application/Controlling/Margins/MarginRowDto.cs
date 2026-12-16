// <copyright file="MarginRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>A row of the explorer: one value of the grouping dimension.</summary>
public sealed record MarginRowDto
{
    /// <summary>Gets the key (an identifier or a geography code; empty when unassigned).</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the label.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the dimension.</summary>
    public string Dimension { get; init; } = string.Empty;

    /// <summary>Gets the figures.</summary>
    public MarginMetricsDto Metrics { get; init; } = new();

    /// <summary>Gets the cumulative share of the net revenue, in the ranking by net revenue.</summary>
    public decimal CumulativeShare { get; init; }

    /// <summary>Gets the class: A up to 80% of the net revenue, B the next 15%, C the rest.</summary>
    public string AbcClass { get; init; } = string.Empty;

    /// <summary>Gets the figures compared with, if the row has them.</summary>
    public MarginMetricsDto? Baseline { get; init; }

    /// <summary>Gets the differences, if the row has a baseline.</summary>
    public IReadOnlyDictionary<string, MarginDeltaDto>? Deltas { get; init; }
}
