// <copyright file="MarginParetoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>The ABC classification of a dimension and the values that erode the margin.</summary>
public sealed record MarginParetoDto
{
    /// <summary>Gets the grouping dimension.</summary>
    public string GroupBy { get; init; } = string.Empty;

    /// <summary>Gets the margin tier.</summary>
    public string MarginTier { get; init; } = string.Empty;

    /// <summary>Gets the totals.</summary>
    public MarginMetricsDto Totals { get; init; } = new();

    /// <summary>Gets the number of values of each class.</summary>
    public MarginClassCountsDto ClassCounts { get; init; } = new(0, 0, 0);

    /// <summary>Gets the curve, by net revenue.</summary>
    public IReadOnlyList<MarginCurvePointDto> Curve { get; init; } = [];

    /// <summary>Gets the values that erode the margin.</summary>
    public IReadOnlyList<MarginOutlierDto> Outliers { get; init; } = [];
}
