// <copyright file="MarginExploreDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>A page of the rows of one grouping dimension, after the drill path.</summary>
public sealed record MarginExploreDto
{
    /// <summary>Gets the grouping dimension.</summary>
    public string GroupBy { get; init; } = string.Empty;

    /// <summary>Gets the margin tier.</summary>
    public string MarginTier { get; init; } = string.Empty;

    /// <summary>Gets the first day.</summary>
    public DateOnly DateFrom { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly DateTo { get; init; }

    /// <summary>Gets the comparison mode.</summary>
    public string CompareMode { get; init; } = string.Empty;

    /// <summary>Gets the drill path applied.</summary>
    public IReadOnlyList<MarginDrillStep> DrillPath { get; init; } = [];

    /// <summary>Gets the dimensions that can be drilled into next.</summary>
    public IReadOnlyList<string> NextDimensions { get; init; } = [];

    /// <summary>Gets the totals after the filters and the drill path.</summary>
    public MarginMetricsDto Totals { get; init; } = new();

    /// <summary>Gets the rows of the page.</summary>
    public IReadOnlyList<MarginRowDto> Data { get; init; } = [];

    /// <summary>Gets the paging.</summary>
    public MarginPageDto Meta { get; init; } = new(0, 1, 50, 1);
}
