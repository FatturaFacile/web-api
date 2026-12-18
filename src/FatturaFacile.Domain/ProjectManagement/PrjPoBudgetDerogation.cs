// <copyright file="PrjPoBudgetDerogation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A request to exceed the budget of a WBS node and cost category with a purchase order, waiting for a decision (control tower).</summary>
public sealed class PrjPoBudgetDerogation : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the WBS node.</summary>
    public Guid WbsNodeId { get; set; }

    /// <summary>Gets or sets the purchase order.</summary>
    public Guid PurchaseOrderId { get; set; }

    /// <summary>Gets or sets the cost category.</summary>
    public string CostCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount of the order.</summary>
    public decimal RequestedAmount { get; set; }

    /// <summary>Gets or sets the authorized budget.</summary>
    public decimal AuthorizedBudget { get; set; }

    /// <summary>Gets or sets the exposure before the order.</summary>
    public decimal CurrentExposure { get; set; }

    /// <summary>Gets or sets the amount over the tolerance limit.</summary>
    public decimal OverrunAmount { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PrjLedgerVocabulary.DerogationPending;

    /// <summary>Gets or sets who decided.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets when it was decided.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the notes of the decision.</summary>
    public string? DecisionNotes { get; set; }

    /// <summary>Gets or sets the change order it was converted to.</summary>
    public Guid? ChangeOrderId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
