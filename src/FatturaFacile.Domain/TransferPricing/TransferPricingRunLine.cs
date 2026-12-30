// <copyright file="TransferPricingRunLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TransferPricing;

/// <summary>The part of one source cost charged to one recipient (table "tp_allocation_run_lines").</summary>
public sealed class TransferPricingRunLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the agreement.</summary>
    public Guid AgreementId { get; set; }

    /// <summary>Gets or sets the recipient entity.</summary>
    public Guid RecipientTenantId { get; set; }

    /// <summary>Gets or sets the company of the recipient.</summary>
    public Guid? RecipientCompanyId { get; set; }

    /// <summary>Gets or sets the treatment of the cost.</summary>
    public string CostClassification { get; set; } = TransferPricingRunVocabulary.EligibleIndirect;

    /// <summary>Gets or sets the treatment before the manual override.</summary>
    public string? OriginalClassification { get; set; }

    /// <summary>Gets or sets the audit note of the manual override.</summary>
    public string? OverrideNote { get; set; }

    /// <summary>Gets or sets the whole cost in the run currency.</summary>
    public decimal RawAmount { get; set; }

    /// <summary>Gets or sets the share of the recipient, in percent.</summary>
    public decimal DriverSharePct { get; set; }

    /// <summary>Gets or sets the part of the cost of the recipient.</summary>
    public decimal AllocatedBaseAmount { get; set; }

    /// <summary>Gets or sets the mark-up percentage.</summary>
    public decimal MarkupPct { get; set; }

    /// <summary>Gets or sets the mark-up.</summary>
    public decimal MarkupAmount { get; set; }

    /// <summary>Gets or sets the charged amount.</summary>
    public decimal TotalLineAmount { get; set; }

    /// <summary>Gets or sets the kind of the source.</summary>
    public string? SourceReferenceType { get; set; }

    /// <summary>Gets or sets the identifier of the source.</summary>
    public string? SourceReferenceId { get; set; }

    /// <summary>Gets or sets the description of the source.</summary>
    public string? SourceDescription { get; set; }

    /// <summary>Gets or sets the ledger account.</summary>
    public string? AccountCode { get; set; }

    /// <summary>Gets or sets the shared cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the posting date of the cost.</summary>
    public DateOnly? PostingDate { get; set; }

    /// <summary>Gets or sets the benefit test evidence, a JSON object.</summary>
    public string? BenefitTestEvidenceJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
