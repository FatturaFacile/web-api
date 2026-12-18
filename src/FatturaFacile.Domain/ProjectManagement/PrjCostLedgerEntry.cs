// <copyright file="PrjCostLedgerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A line of the analytical cost ledger of a project: the committed and actual cost of one source document, in the currency of the document and in the company currency.</summary>
public sealed class PrjCostLedgerEntry : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the task (WBS node) the cost belongs to; none for cost of the whole project.</summary>
    public Guid? WbsNodeId { get; set; }

    /// <summary>Gets or sets the cost centre of an overhead allocation.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets where the line comes from (see PrjLedgerVocabulary).</summary>
    public string SourceType { get; set; } = string.Empty;

    /// <summary>Gets or sets the source document.</summary>
    public string SourceDocumentId { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of the source document.</summary>
    public string? SourceDocumentReference { get; set; }

    /// <summary>Gets or sets the committed amount in the document currency.</summary>
    public decimal CommittedAmount { get; set; }

    /// <summary>Gets or sets the actual amount in the document currency.</summary>
    public decimal ActualAmount { get; set; }

    /// <summary>Gets or sets the currency of the document.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the company currency per unit of the document currency.</summary>
    public decimal ExchangeRate { get; set; } = 1m;

    /// <summary>Gets or sets the committed amount in the company currency.</summary>
    public decimal BaseCurrencyCommittedAmount { get; set; }

    /// <summary>Gets or sets the actual amount in the company currency.</summary>
    public decimal BaseCurrencyActualAmount { get; set; }

    /// <summary>Gets or sets the posting day.</summary>
    public DateOnly PostingDate { get; set; }

    /// <summary>Gets or sets a value indicating whether the line is reconciled with the general ledger.</summary>
    public bool IsReconciled { get; set; }

    /// <summary>Gets or sets the reconciliation reference.</summary>
    public string? ReconciliationRef { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
