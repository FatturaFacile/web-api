// <copyright file="IndustrialCostCenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>A cost center of the BAB with its capacity and imputed cost parameters (Laravel "industrial_cost_centers").</summary>
public sealed class IndustrialCostCenter : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the parent center.</summary>
    public Guid? ParentId { get; set; }

    /// <summary>Gets or sets the code, unique within the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the class.</summary>
    public string Category { get; set; } = CostCenterCategories.ProductionDirect;

    /// <summary>Gets or sets the functional sub category.</summary>
    public string? SubCategory { get; set; }

    /// <summary>Gets or sets the position in the waterfall.</summary>
    public int AllocationOrder { get; set; }

    /// <summary>Gets or sets the normal capacity in hours.</summary>
    public decimal CapacityNormalHours { get; set; }

    /// <summary>Gets or sets the practical capacity in hours.</summary>
    public decimal CapacityPracticalHours { get; set; }

    /// <summary>Gets or sets the monthly fixed costs.</summary>
    public decimal FixedCostPool { get; set; }

    /// <summary>Gets or sets the monthly variable costs.</summary>
    public decimal VariableCostPool { get; set; }

    /// <summary>Gets or sets the replacement value depreciation delta.</summary>
    public decimal KalkulatorischeDepreciationDelta { get; set; }

    /// <summary>Gets or sets the yearly imputed interest rate, as a fraction.</summary>
    public decimal KalkulatorischeInterestRate { get; set; }

    /// <summary>Gets or sets the invested operating capital.</summary>
    public decimal InvestedCapitalBase { get; set; }

    /// <summary>Gets or sets the standard hourly rate.</summary>
    public decimal StandardHourlyRate { get; set; }

    /// <summary>Gets or sets the linked MES machine center.</summary>
    public Guid? MesMachineCenterId { get; set; }

    /// <summary>Gets or sets the ledger account prefix that feeds the primary costs.</summary>
    public string? GlAccountPrefix { get; set; }

    /// <summary>Gets or sets a value indicating whether the center takes part in the runs.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
