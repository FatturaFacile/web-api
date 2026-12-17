// <copyright file="KpiWorkCenterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Kpis;

/// <summary>The OEE inputs of a work center; a ratio without data is null.</summary>
public sealed record KpiWorkCenterDto
{
    /// <summary>Gets the work center.</summary>
    public Guid WorkCenterId { get; init; }

    /// <summary>Gets the code.</summary>
    public string WorkCenterCode { get; init; } = string.Empty;

    /// <summary>Gets the setup plus run minutes.</summary>
    public decimal OperatingMinutes { get; init; }

    /// <summary>Gets the run minutes.</summary>
    public decimal RunMinutes { get; init; }

    /// <summary>Gets the downtime.</summary>
    public decimal DowntimeMinutes { get; init; }

    /// <summary>Gets the planned run minutes of the units processed.</summary>
    public decimal IdealMinutes { get; init; }

    /// <summary>Gets the good units.</summary>
    public decimal GoodUnits { get; init; }

    /// <summary>Gets the processed units.</summary>
    public decimal TotalUnits { get; init; }

    /// <summary>Gets the calendar capacity.</summary>
    public decimal AvailableHours { get; init; }

    /// <summary>Gets the operating time over the capacity.</summary>
    public decimal? UtilizationPercent { get; init; }

    /// <summary>Gets the availability ratio.</summary>
    public decimal? Availability { get; init; }

    /// <summary>Gets the performance ratio.</summary>
    public decimal? Performance { get; init; }

    /// <summary>Gets the quality ratio.</summary>
    public decimal? Quality { get; init; }

    /// <summary>Gets the product of the three ratios.</summary>
    public decimal? Oee { get; init; }
}
