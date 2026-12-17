// <copyright file="WorkCenterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>A work center.</summary>
public sealed record WorkCenterDto
{
    /// <summary>Gets the weekly calendar, only for a single work center.</summary>
    public IReadOnlyList<WorkCenterShiftDto>? Shifts { get; init; }

    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string WorkCenterCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the department.</summary>
    public string? DepartmentCode { get; init; }

    /// <summary>Gets the capacity hours.</summary>
    public decimal CapacityHoursPerDay { get; init; }

    /// <summary>Gets the efficiency.</summary>
    public decimal EfficiencyRate { get; init; }

    /// <summary>Gets the availability.</summary>
    public decimal AvailabilityRate { get; init; }

    /// <summary>Gets the labor rate.</summary>
    public decimal HourlyCostRate { get; init; }

    /// <summary>Gets the overhead rate.</summary>
    public decimal HourlyOverheadRate { get; init; }

    /// <summary>Gets the setup rate.</summary>
    public decimal HourlySetupCostRate { get; init; }

    /// <summary>Gets the machine rate.</summary>
    public decimal HourlyMachineRunCostRate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the parent.</summary>
    public Guid? ParentWorkCenterId { get; init; }

    /// <summary>Gets the working calendar.</summary>
    public Guid? WorkingCalendarId { get; init; }

    /// <summary>Gets the parallel units.</summary>
    public int ParallelCapacityUnits { get; init; }

    /// <summary>Gets the OEE target.</summary>
    public decimal OeeTargetPercent { get; init; }

    /// <summary>Gets the availability target.</summary>
    public decimal? AvailabilityTargetPercent { get; init; }

    /// <summary>Gets the performance target.</summary>
    public decimal? PerformanceTargetPercent { get; init; }

    /// <summary>Gets the quality target.</summary>
    public decimal? QualityTargetPercent { get; init; }

    /// <summary>Gets the currency.</summary>
    public string CurrencyCode { get; init; } = string.Empty;

    /// <summary>Gets the queue time.</summary>
    public int DefaultQueueWaitMinutes { get; init; }

    /// <summary>Gets the move time.</summary>
    public int DefaultMoveTimeMinutes { get; init; }

    /// <summary>Gets the alternates.</summary>
    public IReadOnlyList<Guid> AlternateWorkCenterIds { get; init; } = [];

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
