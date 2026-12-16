// <copyright file="IndustrialAllocationRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>The monthly secondary allocation with its audit trail and analytical postings (Laravel "cost_allocation_cascade_runs").</summary>
public sealed class IndustrialAllocationRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the year.</summary>
    public int PeriodYear { get; set; }

    /// <summary>Gets or sets the month.</summary>
    public int PeriodMonth { get; set; }

    /// <summary>Gets or sets the valuation standard.</summary>
    public string AccountingStandard { get; set; } = AccountingStandards.SwissBabFer;

    /// <summary>Gets or sets the algorithm.</summary>
    public string AllocationMethod { get; set; } = AllocationMethods.StepDown;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = AllocationRunStatuses.Draft;

    /// <summary>Gets or sets the audit trail of the allocation, as JSON.</summary>
    public string? StepDownAllocationsJson { get; set; }

    /// <summary>Gets or sets the imputed cost adjustments, as JSON.</summary>
    public string? ImputedAdjustmentsJson { get; set; }

    /// <summary>Gets or sets the analytical journal entries, as JSON.</summary>
    public string? JournalEntriesJson { get; set; }

    /// <summary>Gets or sets who ran the allocation.</summary>
    public Guid? ExecutedBy { get; set; }

    /// <summary>Gets or sets when the period was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets the period and standard of a closed run: unique per tenant, so a period cannot be closed twice.</summary>
    public string? ClosedKey { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
