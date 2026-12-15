// <copyright file="ReconciliationProposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A ranked suggestion of the smart reconciliation ("reconciliation_proposals"): one statement line, one open document, the rule
/// that found it and its confidence (0-100). The matched amount settles the document, the fee is the bank charge, the exchange
/// difference the gain (positive) or loss of a conversion, the residual what stays open.
/// </summary>
public sealed class ReconciliationProposal : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the statement line.</summary>
    public Guid BankStatementLineId { get; set; }

    /// <summary>Gets or sets the kind of document, "invoice" or "passive_invoice".</summary>
    public string DocumentType { get; set; } = string.Empty;

    /// <summary>Gets or sets the document.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the number of the document.</summary>
    public string DocumentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the rule that found the match.</summary>
    public string Rule { get; set; } = string.Empty;

    /// <summary>Gets or sets the confidence, 0 to 100.</summary>
    public int Confidence { get; set; }

    /// <summary>Gets or sets how the amount settles the document ("exact", "fee_tolerance", "partial" or "fx").</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Gets or sets the comma separated reasons of the match.</summary>
    public string Reasons { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount that settles the document, in its currency.</summary>
    public decimal MatchedAmount { get; set; }

    /// <summary>Gets or sets the bank charge, in the currency of the document.</summary>
    public decimal FeeAmount { get; set; }

    /// <summary>Gets or sets the exchange difference in the currency of the document.</summary>
    public decimal FxDifference { get; set; }

    /// <summary>Gets or sets what stays open on the document.</summary>
    public decimal ResidualAmount { get; set; }

    /// <summary>Gets or sets the currency of the document.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the rate that converts the line currency into the document currency.</summary>
    public decimal? Rate { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ReconciliationProposalStatuses.Pending;

    /// <summary>Gets or sets when the proposal was booked.</summary>
    public DateTime? AppliedAt { get; set; }

    /// <summary>Gets or sets who booked it; null for an automatic application.</summary>
    public Guid? AppliedBy { get; set; }

    /// <summary>Gets or sets the source id of the ledger entry of the exchange difference, new at every application.</summary>
    public Guid? FxPostingId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
