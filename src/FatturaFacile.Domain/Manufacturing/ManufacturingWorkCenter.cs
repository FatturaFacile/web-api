// <copyright file="ManufacturingWorkCenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A work center with its capacity and cost rates.</summary>
public sealed class ManufacturingWorkCenter : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the department.</summary>
    public string? DepartmentCode { get; set; }

    /// <summary>Gets or sets the gross capacity hours per day.</summary>
    public decimal CapacityHoursPerDay { get; set; } = 8m;

    /// <summary>Gets or sets the efficiency percentage.</summary>
    public decimal EfficiencyRate { get; set; } = 100m;

    /// <summary>Gets or sets the availability percentage.</summary>
    public decimal AvailabilityRate { get; set; } = 100m;

    /// <summary>Gets or sets the labor cost per hour.</summary>
    public decimal HourlyCostRate { get; set; }

    /// <summary>Gets or sets the overhead cost per hour.</summary>
    public decimal HourlyOverheadRate { get; set; }

    /// <summary>Gets or sets the setup cost per hour.</summary>
    public decimal HourlySetupCostRate { get; set; }

    /// <summary>Gets or sets the machine cost per hour.</summary>
    public decimal HourlyMachineRunCostRate { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="ManufacturingVocabulary.WorkCenterStatuses"/>.</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets the warehouse of the work center.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the parent work center.</summary>
    public Guid? ParentWorkCenterId { get; set; }

    /// <summary>Gets or sets the units working in parallel.</summary>
    public int ParallelCapacityUnits { get; set; } = 1;

    /// <summary>Gets or sets the OEE target.</summary>
    public decimal OeeTargetPercent { get; set; } = 80m;

    /// <summary>Gets or sets the availability target.</summary>
    public decimal? AvailabilityTargetPercent { get; set; }

    /// <summary>Gets or sets the performance target.</summary>
    public decimal? PerformanceTargetPercent { get; set; }

    /// <summary>Gets or sets the quality target.</summary>
    public decimal? QualityTargetPercent { get; set; }

    /// <summary>Gets or sets the currency of the rates.</summary>
    public string CurrencyCode { get; set; } = "EUR";

    /// <summary>Gets or sets the default queue time.</summary>
    public int DefaultQueueWaitMinutes { get; set; }

    /// <summary>Gets or sets the default move time.</summary>
    public int DefaultMoveTimeMinutes { get; set; }

    /// <summary>Gets or sets the alternate work centers.</summary>
    public IList<Guid> AlternateWorkCenterIds { get; set; } = [];

    /// <summary>Gets or sets the working calendar that schedules the operations.</summary>
    public Guid? WorkingCalendarId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
