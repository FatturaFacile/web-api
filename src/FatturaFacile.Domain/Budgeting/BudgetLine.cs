// <copyright file="BudgetLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Budgeting;

/// <summary>The amount budgeted on an account (and cost center and project) in a fiscal period (Laravel "budget_lines").</summary>
public sealed class BudgetLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the version.</summary>
    public Guid VersionId { get; set; }

    /// <summary>Gets or sets the ledger account.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the fiscal period, 1 to 12.</summary>
    public int Period { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal? Quantity { get; set; }

    /// <summary>Gets or sets the unit price.</summary>
    public decimal? UnitPrice { get; set; }

    /// <summary>Gets or sets where the amount comes from.</summary>
    public string Source { get; set; } = BudgetLineSources.Manual;

    /// <summary>Gets or sets the driver that generated the line.</summary>
    public Guid? DriverId { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
