// <copyright file="ReportColumnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>A column of a report.</summary>
/// <param name="Key">The key of the column in the rows.</param>
/// <param name="Label">The label.</param>
/// <param name="Kind">"dimension", "measure" or "comparison".</param>
/// <param name="Type">The type of a dimension.</param>
/// <param name="Granularity">The granularity of a date dimension.</param>
/// <param name="Unit">The unit of a measure.</param>
/// <param name="Additive">Whether the values of a measure can be added up.</param>
public sealed record ReportColumnDto(
    string Key,
    string Label,
    string Kind,
    string? Type = null,
    string? Granularity = null,
    string? Unit = null,
    bool? Additive = null)
{
    /// <summary>The kind of a grouping column.</summary>
    public const string Dimension = "dimension";

    /// <summary>The kind of a measure column.</summary>
    public const string Measure = "measure";

    /// <summary>The kind of a comparison column.</summary>
    public const string Comparison = "comparison";
}
