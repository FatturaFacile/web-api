// <copyright file="SnapshotComparisonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A snapshot of a saved query next to the figures of today.</summary>
/// <param name="TakenOn">The day of the snapshot.</param>
/// <param name="Columns">The dimensions and the measures.</param>
/// <param name="Rows">One row per member combination; a measure cell holds the snapshot, current and change figures.</param>
public sealed record SnapshotComparisonDto(
    DateOnly TakenOn,
    IReadOnlyList<BiQueryColumnDto> Columns,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Rows);
