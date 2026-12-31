// <copyright file="AeoComplianceAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// One AEO reconciliation or partner check of an authorization ("aeo_compliance_audits").
/// </summary>
public sealed class AeoComplianceAudit : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the authorization.</summary>
    public Guid AuthorizationId { get; set; }

    /// <summary>Gets or sets the audit type.</summary>
    public string AuditType { get; set; } = string.Empty;

    /// <summary>Gets or sets the audit date.</summary>
    public DateOnly AuditDate { get; set; }

    /// <summary>Gets or sets the audited lot.</summary>
    public Guid? MrnLotId { get; set; }

    /// <summary>Gets or sets the audited product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the physical quantity.</summary>
    public decimal WmsPhysicalQuantity { get; set; }

    /// <summary>Gets or sets the ledger quantity.</summary>
    public decimal CustomsLedgerQuantity { get; set; }

    /// <summary>Gets or sets the difference.</summary>
    public decimal DiscrepancyQuantity { get; set; }

    /// <summary>Gets or sets the outcome.</summary>
    public string DiscrepancyStatus { get; set; } = BondedWarehouseVocabulary.DiscrepancyMatched;

    /// <summary>Gets or sets the partner or carrier.</summary>
    public string? PartnerOrCarrierName { get; set; }

    /// <summary>Gets or sets the AEO status of the partner.</summary>
    public string? PartnerAeoStatus { get; set; }

    /// <summary>Gets or sets a value indicating whether the security seal was verified.</summary>
    public bool SecuritySealVerified { get; set; }

    /// <summary>Gets or sets the findings.</summary>
    public string? Findings { get; set; }

    /// <summary>Gets or sets the corrective action.</summary>
    public string? CorrectiveAction { get; set; }

    /// <summary>Gets or sets the auditor.</summary>
    public Guid? AuditorUserId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
