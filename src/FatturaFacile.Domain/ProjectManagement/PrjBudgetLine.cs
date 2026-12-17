// <copyright file="PrjBudgetLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A line of a project budget (table "prj_budget_lines").</summary>
public sealed class PrjBudgetLine : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the budget.</summary>
    public Guid BudgetId { get; set; }

    /// <summary>Gets or sets the phase.</summary>
    public Guid? PhaseId { get; set; }

    /// <summary>Gets or sets the cost category.</summary>
    public string CostCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the planned quantity.</summary>
    public decimal PlannedQuantity { get; set; }

    /// <summary>Gets or sets the planned unit cost.</summary>
    public decimal PlannedUnitCost { get; set; }

    /// <summary>Gets or sets the planned cost.</summary>
    public decimal PlannedTotalCost { get; set; }

    /// <summary>Gets or sets the planned revenue.</summary>
    public decimal PlannedRevenueAmount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
