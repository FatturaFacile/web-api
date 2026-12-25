// <copyright file="ChartConfig.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>How a pivot is drawn.</summary>
/// <param name="Enabled">Whether there is a chart.</param>
/// <param name="ChartType">The kind of chart.</param>
/// <param name="XAxis">The dimension of the axis.</param>
/// <param name="Series">The values drawn; all of them when empty.</param>
/// <param name="ShowLegend">Whether the legend is shown.</param>
/// <param name="ShowDataLabels">Whether the values are written.</param>
public sealed record ChartConfig(
    [property: JsonPropertyName("enabled")] bool Enabled,
    [property: JsonPropertyName("chartType")] string ChartType,
    [property: JsonPropertyName("xAxis")] string? XAxis,
    [property: JsonPropertyName("series")] IReadOnlyList<string> Series,
    [property: JsonPropertyName("showLegend")] bool ShowLegend,
    [property: JsonPropertyName("showDataLabels")] bool ShowDataLabels)
{
    /// <summary>Gets no chart.</summary>
    public static ChartConfig None { get; } = new(Enabled: false, "bar", XAxis: null, [], ShowLegend: true, ShowDataLabels: false);
}
