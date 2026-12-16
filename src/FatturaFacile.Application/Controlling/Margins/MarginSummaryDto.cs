// <copyright file="MarginSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>The totals of a period and the differences with the baseline.</summary>
public sealed record MarginSummaryDto
{
    /// <summary>Gets the first day.</summary>
    public DateOnly DateFrom { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly DateTo { get; init; }

    /// <summary>Gets the margin tier.</summary>
    public string MarginTier { get; init; } = string.Empty;

    /// <summary>Gets the comparison mode.</summary>
    public string CompareMode { get; init; } = string.Empty;

    /// <summary>Gets the totals.</summary>
    public MarginMetricsDto Totals { get; init; } = new();

    /// <summary>Gets the totals compared with, when a comparison was asked.</summary>
    public MarginMetricsDto? Baseline { get; init; }

    /// <summary>Gets the differences, when a comparison was asked.</summary>
    public IReadOnlyDictionary<string, MarginDeltaDto>? Deltas { get; init; }
}
