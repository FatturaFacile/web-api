// <copyright file="PrjCostCommitment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The real-time cost exposure of one WBS node and cost category: committed, received but not invoiced, and actual (control tower).</summary>
public sealed class PrjCostCommitment : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the WBS node.</summary>
    public Guid WbsNodeId { get; set; }

    /// <summary>Gets or sets the cost category.</summary>
    public string CostCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the committed amount not yet received.</summary>
    public decimal CommittedUninvoicedAmount { get; set; }

    /// <summary>Gets or sets the received amount not yet invoiced.</summary>
    public decimal ReceivedUninvoicedAccrualAmount { get; set; }

    /// <summary>Gets or sets the invoiced or labour amount.</summary>
    public decimal ActualInvoicedOrLaborAmount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
