// <copyright file="WorkCenterFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>The changeable fields of a work center.</summary>
public abstract record WorkCenterFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> WorkCenterCode { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the department.</summary>
    public Optional<string?> DepartmentCode { get; init; }

    /// <summary>Gets the capacity hours.</summary>
    public Optional<decimal?> CapacityHoursPerDay { get; init; }

    /// <summary>Gets the efficiency.</summary>
    public Optional<decimal?> EfficiencyRate { get; init; }

    /// <summary>Gets the availability.</summary>
    public Optional<decimal?> AvailabilityRate { get; init; }

    /// <summary>Gets the labor rate.</summary>
    public Optional<decimal?> HourlyCostRate { get; init; }

    /// <summary>Gets the overhead rate.</summary>
    public Optional<decimal?> HourlyOverheadRate { get; init; }

    /// <summary>Gets the setup rate.</summary>
    public Optional<decimal?> HourlySetupCostRate { get; init; }

    /// <summary>Gets the machine rate.</summary>
    public Optional<decimal?> HourlyMachineRunCostRate { get; init; }

    /// <summary>Gets the OEE target.</summary>
    public Optional<decimal?> OeeTargetPercent { get; init; }

    /// <summary>Gets the availability target.</summary>
    public Optional<decimal?> AvailabilityTargetPercent { get; init; }

    /// <summary>Gets the performance target.</summary>
    public Optional<decimal?> PerformanceTargetPercent { get; init; }

    /// <summary>Gets the quality target.</summary>
    public Optional<decimal?> QualityTargetPercent { get; init; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the working calendar.</summary>
    public Optional<Guid?> WorkingCalendarId { get; init; }

    /// <summary>Gets the parent.</summary>
    public Optional<Guid?> ParentWorkCenterId { get; init; }

    /// <summary>Gets the parallel units.</summary>
    public Optional<int?> ParallelCapacityUnits { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> CurrencyCode { get; init; }

    /// <summary>Gets the queue time.</summary>
    public Optional<int?> DefaultQueueWaitMinutes { get; init; }

    /// <summary>Gets the move time.</summary>
    public Optional<int?> DefaultMoveTimeMinutes { get; init; }

    /// <summary>Gets the alternates.</summary>
    public Optional<IReadOnlyList<string>?> AlternateWorkCenterIds { get; init; }
}
