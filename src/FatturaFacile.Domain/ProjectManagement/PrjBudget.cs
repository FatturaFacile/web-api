// <copyright file="PrjBudget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The budget of a project by cost category (table "prj_budgets").</summary>
public sealed class PrjBudget : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of the latest version.</summary>
    public int CurrentVersionNumber { get; set; }

    /// <summary>Gets or sets the revenue budget.</summary>
    public decimal TotalRevenueBudget { get; set; }

    /// <summary>Gets or sets the cost budget, the sum of the categories.</summary>
    public decimal TotalCostBudget { get; set; }

    /// <summary>Gets or sets the labour budget.</summary>
    public decimal LabourBudget { get; set; }

    /// <summary>Gets or sets the material budget.</summary>
    public decimal MaterialBudget { get; set; }

    /// <summary>Gets or sets the supplier budget.</summary>
    public decimal SupplierBudget { get; set; }

    /// <summary>Gets or sets the fleet budget.</summary>
    public decimal FleetBudget { get; set; }

    /// <summary>Gets or sets the expense budget.</summary>
    public decimal ExpenseBudget { get; set; }

    /// <summary>Gets or sets the contingency.</summary>
    public decimal ContingencyBudget { get; set; }

    /// <summary>Gets or sets the projected margin.</summary>
    public decimal ProjectedMarginAmount { get; set; }

    /// <summary>Gets or sets the projected margin percentage.</summary>
    public decimal ProjectedMarginPercentage { get; set; }

    /// <summary>Gets or sets who approved.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when it was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
