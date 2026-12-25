// <copyright file="KpiSnapshotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>A stored value of an indicator.</summary>
/// <param name="Kpi">The indicator.</param>
/// <param name="SnapshotDate">The day of the snapshot.</param>
/// <param name="PeriodFrom">The first day described.</param>
/// <param name="PeriodTo">The last day described.</param>
/// <param name="Value">The value.</param>
/// <param name="Details">The details.</param>
/// <param name="ComputedAt">When it was calculated (UTC).</param>
public sealed record KpiSnapshotDto(
    string Kpi,
    DateOnly SnapshotDate,
    DateOnly PeriodFrom,
    DateOnly PeriodTo,
    string? Value,
    IReadOnlyDictionary<string, object?>? Details,
    DateTime ComputedAt);
