// <copyright file="PrjCostAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The share of a cost entry carried by a task (table "prj_cost_allocations").</summary>
public sealed class PrjCostAllocation : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the cost entry.</summary>
    public Guid CostEntryId { get; set; }

    /// <summary>Gets or sets the task.</summary>
    public Guid TaskId { get; set; }

    /// <summary>Gets or sets the percentage.</summary>
    public decimal AllocationPercentage { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal AllocatedAmount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
