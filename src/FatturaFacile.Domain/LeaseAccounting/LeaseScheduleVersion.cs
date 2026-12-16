// <copyright file="LeaseScheduleVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaseAccounting;

/// <summary>One measurement of a lease: the initial one or a remeasurement (Laravel "lease_schedule_versions").</summary>
public sealed class LeaseScheduleVersion : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the lease.</summary>
    public Guid LeaseContractId { get; set; }

    /// <summary>Gets or sets the version number.</summary>
    public int VersionNumber { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string Reason { get; set; } = LeaseCatalog.InitialReason;

    /// <summary>Gets or sets the date the measurement takes effect.</summary>
    public DateOnly EffectiveDate { get; set; }

    /// <summary>Gets or sets the first period of the version.</summary>
    public int StartPeriodNumber { get; set; }

    /// <summary>Gets or sets the last period of the version.</summary>
    public int EndPeriodNumber { get; set; }

    /// <summary>Gets or sets the discount rate in percent.</summary>
    public decimal DiscountRatePercent { get; set; }

    /// <summary>Gets or sets the payment in force at the first period.</summary>
    public decimal PaymentAmount { get; set; }

    /// <summary>Gets or sets the liability before the measurement.</summary>
    public decimal LiabilityBefore { get; set; }

    /// <summary>Gets or sets the liability after the measurement.</summary>
    public decimal LiabilityAfter { get; set; }

    /// <summary>Gets or sets the right-of-use asset before the measurement.</summary>
    public decimal RouBefore { get; set; }

    /// <summary>Gets or sets the right-of-use asset after the measurement.</summary>
    public decimal RouAfter { get; set; }

    /// <summary>Gets or sets the change of the liability.</summary>
    public decimal LiabilityAdjustment { get; set; }

    /// <summary>Gets or sets the change of the asset.</summary>
    public decimal RouAdjustment { get; set; }

    /// <summary>Gets or sets the gain recognised in the result.</summary>
    public decimal ResultAmount { get; set; }

    /// <summary>Gets or sets the undiscounted total of the payments.</summary>
    public decimal TotalUndiscounted { get; set; }

    /// <summary>Gets or sets the journal entry of the measurement.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = LeaseCatalog.CurrentVersion;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
