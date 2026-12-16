// <copyright file="ApportionmentRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AnalyticalAccounting;

/// <summary>
/// A monthly step-down apportionment run: a stored snapshot of what a schedule moves between the centers in a period, first as a
/// preview, then consolidated (the entries are posted and the period is locked) and possibly reversed. The Laravel table
/// "apportionment_runs".
/// </summary>
public sealed class ApportionmentRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the schedule the run follows.</summary>
    public Guid? ApportionmentScheduleId { get; set; }

    /// <summary>Gets or sets the month, as "yyyy-MM".</summary>
    public string PeriodKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day of the month.</summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>Gets or sets the last day of the month.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the status: PREVIEW, CONSOLIDATED or REVERSED.</summary>
    public string Status { get; set; } = "PREVIEW";

    /// <summary>Gets or sets the cost the sending centers had to apportion, with 4 decimals.</summary>
    public decimal TotalPool { get; set; }

    /// <summary>Gets or sets the cost that was apportioned, with 4 decimals.</summary>
    public decimal TotalAllocated { get; set; }

    /// <summary>Gets or sets the cost that stayed on the senders, with 4 decimals.</summary>
    public decimal TotalUnallocated { get; set; }

    /// <summary>Gets or sets the warnings of the computation, as a JSON array.</summary>
    public string? WarningsJson { get; set; }

    /// <summary>Gets or sets when the run was consolidated.</summary>
    public DateTime? ConsolidatedAt { get; set; }

    /// <summary>Gets or sets who consolidated the run.</summary>
    public Guid? ConsolidatedBy { get; set; }

    /// <summary>Gets or sets when the run was reversed.</summary>
    public DateTime? ReversedAt { get; set; }

    /// <summary>Gets or sets who reversed the run.</summary>
    public Guid? ReversedBy { get; set; }

    /// <summary>Gets or sets the reason of the reversal.</summary>
    public string? ReversalReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
