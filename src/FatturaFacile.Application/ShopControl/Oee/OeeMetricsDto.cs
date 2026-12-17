// <copyright file="OeeMetricsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>The figures of a period.</summary>
public record OeeMetricsDto
{
    /// <summary>Initializes a new instance of the <see cref="OeeMetricsDto"/> class.</summary>
    public OeeMetricsDto()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OeeMetricsDto"/> class copying only the figures.</summary>
    /// <param name="source">The figures.</param>
    public OeeMetricsDto(OeeMetricsDto source)
    {
        ArgumentNullException.ThrowIfNull(source);
        ScheduledMinutes = source.ScheduledMinutes;
        PlannedProductionMinutes = source.PlannedProductionMinutes;
        UnplannedDowntimeMinutes = source.UnplannedDowntimeMinutes;
        OperatingMinutes = source.OperatingMinutes;
        GoodUnits = source.GoodUnits;
        ScrapUnits = source.ScrapUnits;
        ReworkUnits = source.ReworkUnits;
        TotalUnits = source.TotalUnits;
        IdealCycleMinutesPerUnit = source.IdealCycleMinutesPerUnit;
        Availability = source.Availability;
        Performance = source.Performance;
        Quality = source.Quality;
        Oee = source.Oee;
        AvailabilityPercent = source.AvailabilityPercent;
        PerformancePercent = source.PerformancePercent;
        QualityPercent = source.QualityPercent;
        OeePercent = source.OeePercent;
    }

    /// <summary>Gets the scheduled minutes.</summary>
    public double ScheduledMinutes { get; init; }

    /// <summary>Gets the planned production minutes.</summary>
    public double PlannedProductionMinutes { get; init; }

    /// <summary>Gets the unplanned downtime.</summary>
    public double UnplannedDowntimeMinutes { get; init; }

    /// <summary>Gets the operating minutes.</summary>
    public double OperatingMinutes { get; init; }

    /// <summary>Gets the good units.</summary>
    public double GoodUnits { get; init; }

    /// <summary>Gets the scrapped units.</summary>
    public double ScrapUnits { get; init; }

    /// <summary>Gets the reworked units.</summary>
    public double ReworkUnits { get; init; }

    /// <summary>Gets the units processed.</summary>
    public double TotalUnits { get; init; }

    /// <summary>Gets the ideal cycle.</summary>
    public double IdealCycleMinutesPerUnit { get; init; }

    /// <summary>Gets the availability, 0 to 1.</summary>
    public double Availability { get; init; }

    /// <summary>Gets the performance, 0 to 1.</summary>
    public double Performance { get; init; }

    /// <summary>Gets the quality, 0 to 1.</summary>
    public double Quality { get; init; }

    /// <summary>Gets the effectiveness, 0 to 1.</summary>
    public double Oee { get; init; }

    /// <summary>Gets the availability in percent.</summary>
    public double AvailabilityPercent { get; init; }

    /// <summary>Gets the performance in percent.</summary>
    public double PerformancePercent { get; init; }

    /// <summary>Gets the quality in percent.</summary>
    public double QualityPercent { get; init; }

    /// <summary>Gets the effectiveness in percent.</summary>
    public double OeePercent { get; init; }
}
