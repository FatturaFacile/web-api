// <copyright file="TransferPricingRunInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TransferPricing;

/// <summary>The invoice of the provider and its mirror for one agreement of a run (table "tp_run_invoices").</summary>
public sealed class TransferPricingRunInvoice : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the agreement.</summary>
    public Guid AgreementId { get; set; }

    /// <summary>Gets or sets the recipient entity.</summary>
    public Guid RecipientTenantId { get; set; }

    /// <summary>Gets or sets the invoice of the provider.</summary>
    public Guid? ActiveInvoiceId { get; set; }

    /// <summary>Gets or sets the number of the invoice of the provider.</summary>
    public string? ActiveInvoiceNumber { get; set; }

    /// <summary>Gets or sets the supplier document of the recipient.</summary>
    public Guid? PassiveInvoiceId { get; set; }

    /// <summary>Gets or sets the intercompany transaction.</summary>
    public Guid? TransactionLinkId { get; set; }

    /// <summary>Gets or sets the credit note.</summary>
    public Guid? CreditNoteId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = TransferPricingRunVocabulary.InvoiceIssued;

    /// <summary>Gets or sets the net amount.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the failure message.</summary>
    public string? ErrorMessage { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
