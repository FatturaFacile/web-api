// <copyright file="KpiEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Analytics;

/// <summary>One indicator of a report.</summary>
public sealed record KpiEntryDto
{
    /// <summary>Gets the key.</summary>
    public required string Key { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Label { get; init; }

    /// <summary>Gets the unit.</summary>
    public required string Unit { get; init; }

    /// <summary>Gets the kind.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets a value indicating whether the caller may read the figure.</summary>
    public bool Available { get; init; } = true;

    /// <summary>Gets why the figure or its comparison is missing.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the value.</summary>
    public string? Value { get; init; }

    /// <summary>Gets the details.</summary>
    public IReadOnlyDictionary<string, object?>? Details { get; init; }

    /// <summary>Gets the comparison.</summary>
    public KpiComparisonDto? Comparison { get; init; }

    /// <summary>Gets the change against the comparison.</summary>
    public string? Change { get; init; }

    /// <summary>Gets the change in percent.</summary>
    public string? ChangePercent { get; init; }

    /// <summary>Gets where the figure comes from, when snapshots were asked for.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Source { get; init; }

    /// <summary>Gets the day of the snapshot used.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateOnly? SnapshotDate { get; init; }
}
