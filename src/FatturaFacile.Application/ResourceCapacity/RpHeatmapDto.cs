// <copyright file="RpHeatmapDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The capacity heatmap: one row per employee and one cell per week (or day).</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Granularity">The granularity, week or day.</param>
/// <param name="Thresholds">The load percentages the colour bands start at.</param>
/// <param name="Periods">The first day of every period.</param>
/// <param name="Rows">The employees.</param>
public sealed record RpHeatmapDto(
    DateOnly From,
    DateOnly To,
    string Granularity,
    RpThresholdsDto Thresholds,
    IReadOnlyList<DateOnly> Periods,
    IReadOnlyList<RpHeatmapRowDto> Rows);
