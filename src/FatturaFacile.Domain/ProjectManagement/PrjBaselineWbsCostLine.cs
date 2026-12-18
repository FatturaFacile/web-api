// <copyright file="PrjBaselineWbsCostLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A baseline cost line of one WBS node and cost category (control tower).</summary>
public sealed class PrjBaselineWbsCostLine : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the baseline budget.</summary>
    public Guid BaselineBudgetId { get; set; }

    /// <summary>Gets or sets the WBS node.</summary>
    public Guid WbsNodeId { get; set; }

    /// <summary>Gets or sets the cost category.</summary>
    public string CostCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the budgeted quantity.</summary>
    public decimal BudgetedQty { get; set; }

    /// <summary>Gets or sets the budgeted unit cost.</summary>
    public decimal BudgetedUnitCost { get; set; }

    /// <summary>Gets or sets the baseline cost.</summary>
    public decimal TotalBaselineCost { get; set; }

    /// <summary>Gets or sets the approved variations.</summary>
    public decimal ApprovedVariations { get; set; }

    /// <summary>Gets or sets the revised budget.</summary>
    public decimal RevisedBudget { get; set; }

    /// <summary>Gets or sets the manual estimate to complete.</summary>
    public decimal? ManualEtcOverride { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
