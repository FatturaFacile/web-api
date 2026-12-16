// <copyright file="ApportionmentScheduleStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AnalyticalAccounting;

/// <summary>
/// A step of a step-down schedule: one sending center (optionally with its descendants), the driver that weights the receivers and,
/// for fixed percentages, the weights themselves. The Laravel table "apportionment_schedule_steps".
/// </summary>
public sealed class ApportionmentScheduleStep : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the schedule.</summary>
    public Guid ApportionmentScheduleId { get; set; }

    /// <summary>Gets or sets the position of the step in the cascade, from 1.</summary>
    public int StepOrder { get; set; } = 1;

    /// <summary>Gets or sets the sending center.</summary>
    public Guid SourceCenterId { get; set; }

    /// <summary>Gets or sets the allocation driver; the first active driver of the type is used when it is not set.</summary>
    public Guid? AllocationDriverId { get; set; }

    /// <summary>Gets or sets the driver type (AREA_SQM, HEADCOUNT_FTE, MACHINE_HOURS, REVENUE_VOLUME, FIXED_PERCENTAGE or CUSTOM).</summary>
    public string DriverType { get; set; } = "CUSTOM";

    /// <summary>Gets or sets a value indicating whether the descendants of the sender send with it.</summary>
    public bool IncludeDescendants { get; set; }

    /// <summary>Gets or sets the fixed percentages by receiving center, as a JSON object.</summary>
    public string? FixedWeightsJson { get; set; }

    /// <summary>Gets or sets the filter on the receivers ("center_ids" and "categories"), as a JSON object.</summary>
    public string? TargetFilterJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
