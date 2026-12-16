// <copyright file="MarginFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>The query string of the margin reports, as text (Laravel "MarginQueryRequest").</summary>
public sealed record MarginFilter
{
    /// <summary>Gets the first day; defaults to the start of the current year.</summary>
    public string? DateFrom { get; init; }

    /// <summary>Gets the last day; defaults to today.</summary>
    public string? DateTo { get; init; }

    /// <summary>Gets the margin tier.</summary>
    public string? MarginTier { get; init; }

    /// <summary>Gets the comparison mode.</summary>
    public string? CompareMode { get; init; }

    /// <summary>Gets the grouping dimension.</summary>
    public string? GroupBy { get; init; }

    /// <summary>Gets the row dimension of the cross-tab.</summary>
    public string? RowDimension { get; init; }

    /// <summary>Gets the column dimension of the cross-tab.</summary>
    public string? ColDimension { get; init; }

    /// <summary>Gets the measure of the cross-tab.</summary>
    public string? Measure { get; init; }

    /// <summary>Gets the metric the explorer sorts by.</summary>
    public string? Sort { get; init; }

    /// <summary>Gets the sort direction.</summary>
    public string? Direction { get; init; }

    /// <summary>Gets the page.</summary>
    public string? Page { get; init; }

    /// <summary>Gets the page size.</summary>
    public string? PerPage { get; init; }

    /// <summary>Gets the export format.</summary>
    public string? Format { get; init; }

    /// <summary>Gets the values of the fact filters by column name.</summary>
    public IReadOnlyDictionary<string, string> Values { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the drill path.</summary>
    public IReadOnlyList<MarginDrillStep> DrillPath { get; init; } = [];
}
