// <copyright file="CmmsKpiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>The maintenance indicators; those that cannot be computed are empty.</summary>
public sealed record CmmsKpiDto
{
    /// <summary>Gets the period.</summary>
    public QmcKpiPeriodDto Period { get; init; } = new();

    /// <summary>Gets the plants considered.</summary>
    public int AssetCount { get; init; }

    /// <summary>Gets the failures repaired.</summary>
    public int Failures { get; init; }

    /// <summary>Gets the mean time between failures.</summary>
    public decimal? MtbfHours { get; init; }

    /// <summary>Gets the mean time to repair.</summary>
    public decimal? MttrHours { get; init; }

    /// <summary>Gets the availability.</summary>
    public decimal? AvailabilityPct { get; init; }

    /// <summary>Gets the preventive work done on time.</summary>
    public decimal? PmCompliancePct { get; init; }

    /// <summary>Gets the open breakdown work orders.</summary>
    public int OpenBreakdownWo { get; init; }

    /// <summary>Gets the downtime.</summary>
    public decimal TotalDowntimeHours { get; init; }

    /// <summary>Gets the cost.</summary>
    public decimal TotalMaintenanceCost { get; init; }
}
