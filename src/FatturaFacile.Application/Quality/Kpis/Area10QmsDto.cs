// <copyright file="Area10QmsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>The quality side of the dashboard.</summary>
public sealed record Area10QmsDto
{
    /// <summary>Gets the first pass yield; null until quality inspection is ported.</summary>
    public decimal? FpyPercent { get; init; }

    /// <summary>Gets the inspections completed; null until quality inspection is ported.</summary>
    public int? InspectionsCompleted { get; init; }

    /// <summary>Gets the open non-conformities per severity.</summary>
    public IReadOnlyDictionary<string, int> OpenNcrBySeverity { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the cost of poor quality per currency.</summary>
    public IReadOnlyDictionary<string, string> Copq { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the inspection cost of poor quality; null until quality inspection is ported.</summary>
    public string? InspectionCopqTotal { get; init; }

    /// <summary>Gets the active 8D reports; null until quality inspection is ported.</summary>
    [JsonPropertyName("active_8d")]
    public int? Active8D { get; init; }

    /// <summary>Gets the on time closure rate of the actions.</summary>
    public decimal? OnTimeClosureRate { get; init; }

    /// <summary>Gets the overdue calibrations.</summary>
    public int OverdueCalibrations { get; init; }
}
