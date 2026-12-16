// <copyright file="BudgetDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Budgeting;

/// <summary>A quantity and rate that generate budget lines (Laravel "budget_drivers").</summary>
public sealed class BudgetDriver : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the version.</summary>
    public Guid VersionId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the ledger account.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the rate.</summary>
    public decimal Rate { get; set; }

    /// <summary>Gets or sets the allocation rule.</summary>
    public string SpreadMethod { get; set; } = BudgetSpreadMethods.Even;

    /// <summary>Gets or sets the percentages of the periods as a JSON array.</summary>
    public string? PercentagesJson { get; set; }

    /// <summary>Gets or sets the first period.</summary>
    public int StartPeriod { get; set; } = 1;

    /// <summary>Gets or sets the last period.</summary>
    public int EndPeriod { get; set; } = 12;

    /// <summary>Gets or sets a value indicating whether the driver generates lines.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
