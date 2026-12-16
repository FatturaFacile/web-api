// <copyright file="ApportionmentRunAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AnalyticalAccounting;

/// <summary>
/// The share of a sender that goes to one receiver in a run, with the driver that weighted it and the rounding the Largest Remainder
/// split applied. The Laravel table "apportionment_run_allocations".
/// </summary>
public sealed class ApportionmentRunAllocation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid ApportionmentRunId { get; set; }

    /// <summary>Gets or sets the position of the step in the cascade.</summary>
    public int StepOrder { get; set; }

    /// <summary>Gets or sets the sending center.</summary>
    public Guid SourceCenterId { get; set; }

    /// <summary>Gets or sets the receiving center.</summary>
    public Guid TargetCenterId { get; set; }

    /// <summary>Gets or sets the driver type.</summary>
    public string DriverType { get; set; } = string.Empty;

    /// <summary>Gets or sets the driver value of the receiver, with 4 decimals.</summary>
    public decimal DriverValue { get; set; }

    /// <summary>Gets or sets the sum of the driver values of the receivers, with 4 decimals.</summary>
    public decimal DriverTotal { get; set; }

    /// <summary>Gets or sets the share of the receiver, with 8 decimals.</summary>
    public decimal ShareRatio { get; set; }

    /// <summary>Gets or sets the amount that goes to the receiver, with 4 decimals.</summary>
    public decimal AllocatedAmount { get; set; }

    /// <summary>Gets or sets the cents the Largest Remainder split added to or took from the exact share, with 4 decimals.</summary>
    public decimal RoundingAdjustment { get; set; }

    /// <summary>Gets or sets the entry that posted the allocation when the run was consolidated.</summary>
    public Guid? AnalyticalEntryId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
