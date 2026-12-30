// <copyright file="GoldenSignalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The golden signals dashboard.</summary>
public sealed record GoldenSignalsDto
{
    /// <summary>Gets the window in minutes.</summary>
    public int WindowMinutes { get; init; }

    /// <summary>Gets the instant of the report (UTC).</summary>
    public DateTime GeneratedAt { get; init; }

    /// <summary>Gets a value indicating whether anything was measured.</summary>
    public bool HasData { get; init; }

    /// <summary>Gets the figures of the whole window.</summary>
    public required WindowStats Current { get; init; }

    /// <summary>Gets the time series, without the empty steps.</summary>
    public required IReadOnlyList<SignalPointDto> Series { get; init; }

    /// <summary>Gets the unresolved incidents.</summary>
    public required OpenIncidentsDto OpenIncidents { get; init; }

    /// <summary>Gets the newest snapshot of the window (UTC).</summary>
    public DateTime? LastSnapshotAt { get; init; }
}
