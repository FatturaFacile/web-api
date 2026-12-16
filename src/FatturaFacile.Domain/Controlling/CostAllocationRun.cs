// <copyright file="CostAllocationRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Controlling;

/// <summary>A posted (or reversed) overhead allocation of one month (Laravel "cost_allocation_runs").</summary>
public sealed class CostAllocationRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the fiscal month.</summary>
    public int FiscalMonth { get; set; }

    /// <summary>Gets or sets the status: "posted" or "reversed".</summary>
    public string Status { get; set; } = "posted";

    /// <summary>Gets or sets the amount moved by the run.</summary>
    public decimal TotalAllocatedAmount { get; set; }

    /// <summary>Gets or sets the user who posted the run.</summary>
    public Guid? ExecutedBy { get; set; }

    /// <summary>Gets or sets when the run was posted (UTC).</summary>
    public DateTime? ExecutedAt { get; set; }

    /// <summary>Gets or sets when the run was reversed (UTC).</summary>
    public DateTime? ReversedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
