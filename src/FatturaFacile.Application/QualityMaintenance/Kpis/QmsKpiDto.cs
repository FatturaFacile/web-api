// <copyright file="QmsKpiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>The quality indicators.</summary>
public sealed record QmsKpiDto
{
    /// <summary>Gets the period.</summary>
    public QmcKpiPeriodDto Period { get; init; } = new();

    /// <summary>Gets the completed inspections.</summary>
    public int InspectionsCompleted { get; init; }

    /// <summary>Gets the first pass yield.</summary>
    public decimal? FpyPct { get; init; }

    /// <summary>Gets the share passed or conditionally approved.</summary>
    public decimal? PassRatePct { get; init; }

    /// <summary>Gets the share rejected.</summary>
    public decimal? FailRatePct { get; init; }

    /// <summary>Gets the open non-conformities.</summary>
    public QmcSeverityCountsDto OpenNcrBySeverity { get; init; } = new();

    /// <summary>Gets the overdue CAPA and 8D items.</summary>
    [JsonPropertyName("overdue_capa_8d")]
    public int OverdueCapa8d { get; init; }

    /// <summary>Gets the overdue items by kind.</summary>
    [JsonPropertyName("overdue_capa_8d_breakdown")]
    public QmcOverdueBreakdownDto OverdueCapa8dBreakdown { get; init; } = new();

    /// <summary>Gets the cost of poor quality.</summary>
    public QmcCopqDto Copq { get; init; } = new();

    /// <summary>Gets the instruments to calibrate soon.</summary>
    public int InstrumentsDueSoon { get; init; }

    /// <summary>Gets the instruments overdue.</summary>
    public int InstrumentsOverdue { get; init; }

    /// <summary>Gets the instruments out of service.</summary>
    public int InstrumentsOutOfService { get; init; }
}
