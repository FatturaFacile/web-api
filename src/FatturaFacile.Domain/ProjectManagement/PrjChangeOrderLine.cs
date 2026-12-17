// <copyright file="PrjChangeOrderLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The change of one cost category (table "prj_change_order_lines").</summary>
public sealed class PrjChangeOrderLine : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the change order.</summary>
    public Guid ChangeOrderId { get; set; }

    /// <summary>Gets or sets the cost category.</summary>
    public string CostCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity change.</summary>
    public decimal QuantityDelta { get; set; }

    /// <summary>Gets or sets the unit cost change.</summary>
    public decimal UnitCostDelta { get; set; }

    /// <summary>Gets or sets the cost change.</summary>
    public decimal TotalCostDelta { get; set; }

    /// <summary>Gets or sets the revenue change.</summary>
    public decimal RevenueDelta { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
