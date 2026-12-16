// <copyright file="MaintenancePlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>A preventive maintenance plan of an asset or an asset class, triggered by time, meter or both.</summary>
public sealed class MaintenancePlan : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset, if the plan is of one asset.</summary>
    public Guid? AssetId { get; set; }

    /// <summary>Gets or sets the asset class, if the plan is of a class.</summary>
    public Guid? AssetClassId { get; set; }

    /// <summary>Gets or sets the code, unique in the tenant.</summary>
    public string PlanCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the maintenance type.</summary>
    public string MaintenanceType { get; set; } = "preventive";

    /// <summary>Gets or sets the trigger: time, meter or time_or_meter.</summary>
    public string TriggerType { get; set; } = "time";

    /// <summary>Gets or sets the days between two executions.</summary>
    public int FrequencyDays { get; set; } = 90;

    /// <summary>Gets or sets the meter of a meter based plan.</summary>
    public string? MeterCode { get; set; }

    /// <summary>Gets or sets the meter units between two executions.</summary>
    public decimal? MeterIntervalUnits { get; set; }

    /// <summary>Gets or sets the reading the next due meter is counted from.</summary>
    public decimal? LastMeterReading { get; set; }

    /// <summary>Gets or sets the reading at which the plan is due.</summary>
    public decimal? NextDueMeter { get; set; }

    /// <summary>Gets or sets the days before the due date from which a time plan is listed as due.</summary>
    public int LeadTimeDays { get; set; }

    /// <summary>Gets or sets the estimated duration in hours.</summary>
    public decimal? EstimatedDurationHours { get; set; } = 2m;

    /// <summary>Gets or sets the estimated cost.</summary>
    public decimal? EstimatedCost { get; set; } = 0m;

    /// <summary>Gets or sets the date of the last execution.</summary>
    public DateOnly? LastExecutedDate { get; set; }

    /// <summary>Gets or sets the date of the next execution.</summary>
    public DateOnly? NextDueDate { get; set; }

    /// <summary>Gets or sets a value indicating whether the plan is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the checklist as JSON.</summary>
    public string? ChecklistJson { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
