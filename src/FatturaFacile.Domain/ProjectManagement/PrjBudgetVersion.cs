// <copyright file="PrjBudgetVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A frozen version of a project budget (table "prj_budget_versions").</summary>
public sealed class PrjBudgetVersion : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the budget.</summary>
    public Guid BudgetId { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public int VersionNumber { get; set; }

    /// <summary>Gets or sets why the version was written.</summary>
    public string RevisionReason { get; set; } = string.Empty;

    /// <summary>Gets or sets the budget at that time as JSON.</summary>
    public string SnapshotPayload { get; set; } = string.Empty;

    /// <summary>Gets or sets the revenue budget.</summary>
    public decimal TotalRevenueBudget { get; set; }

    /// <summary>Gets or sets the cost budget.</summary>
    public decimal TotalCostBudget { get; set; }

    /// <summary>Gets or sets a value indicating whether it is a baseline.</summary>
    public bool IsBaseline { get; set; }

    /// <summary>Gets or sets who approved.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
