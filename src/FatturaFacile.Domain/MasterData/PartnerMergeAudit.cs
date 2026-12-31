// <copyright file="PartnerMergeAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MasterData;

/// <summary>The record of one partner absorbed by another.</summary>
public sealed class PartnerMergeAudit : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; set; }

    /// <summary>Gets or sets the partner that was kept.</summary>
    public Guid SurvivorPartnerId { get; set; }

    /// <summary>Gets or sets the partner that was archived.</summary>
    public Guid AbsorbedPartnerId { get; set; }

    /// <summary>Gets or sets the fields of the absorbed partner before the merge (JSON).</summary>
    public string Snapshot { get; set; } = "{}";

    /// <summary>Gets or sets the outcome of each differing field (JSON).</summary>
    public string FieldResolutionMap { get; set; } = "{}";

    /// <summary>Gets or sets the invoices moved.</summary>
    public int ReassignedInvoices { get; set; }

    /// <summary>Gets or sets the orders moved.</summary>
    public int ReassignedOrders { get; set; }

    /// <summary>Gets or sets the ledger entries moved.</summary>
    public int ReassignedLedgerEntries { get; set; }

    /// <summary>Gets or sets the rows moved and kept per table column (JSON).</summary>
    public string RelationsSummary { get; set; } = "{}";

    /// <summary>Gets or sets who merged.</summary>
    public Guid? ExecutedByUserId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
