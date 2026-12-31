// <copyright file="PivotChartDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>The chart of a pivot.</summary>
/// <param name="Type">The kind.</param>
/// <param name="Categories">The categories.</param>
/// <param name="Series">The series.</param>
/// <param name="ShowLegend">Whether the legend is shown.</param>
/// <param name="ShowDataLabels">Whether the values are written.</param>
public sealed record PivotChartDto(
    string Type,
    IReadOnlyList<string> Categories,
    IReadOnlyList<PivotSeriesDto> Series,
    bool ShowLegend,
    bool ShowDataLabels);
