// <copyright file="CmmsReliabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Cmms;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>The reliability figures.</summary>
public record CmmsReliabilityDto
{
    /// <summary>Initializes a new instance of the <see cref="CmmsReliabilityDto"/> class.</summary>
    /// <param name="metrics">The figures.</param>
    public CmmsReliabilityDto(CmmsReliabilityMetrics metrics)
    {
        ArgumentNullException.ThrowIfNull(metrics);
        FailuresCount = metrics.FailuresCount;
        DowntimeMinutes = metrics.DowntimeMinutes;
        OperatingHours = metrics.OperatingHours;
        MttrHours = metrics.MttrHours;
        MtbfHours = metrics.MtbfHours;
        AvailabilityPercentage = metrics.AvailabilityPercentage;
        ActiveRepairMttrHours = metrics.ActiveRepairMttrHours;
    }

    /// <summary>Gets the number of failures.</summary>
    public int FailuresCount { get; }

    /// <summary>Gets the downtime.</summary>
    public int DowntimeMinutes { get; }

    /// <summary>Gets the operating hours.</summary>
    public decimal OperatingHours { get; }

    /// <summary>Gets the mean time to restore.</summary>
    public decimal? MttrHours { get; }

    /// <summary>Gets the mean time between failures.</summary>
    public decimal? MtbfHours { get; }

    /// <summary>Gets the availability.</summary>
    public decimal AvailabilityPercentage { get; }

    /// <summary>Gets the mean repair time.</summary>
    public decimal? ActiveRepairMttrHours { get; }
}
