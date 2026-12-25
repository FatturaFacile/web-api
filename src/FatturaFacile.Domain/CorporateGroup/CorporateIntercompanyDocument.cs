// <copyright file="CorporateIntercompanyDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CorporateGroup;

/// <summary>One of the four documents of an intercompany operation (table "intercompany_documents").</summary>
public sealed class CorporateIntercompanyDocument : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the operation.</summary>
    public Guid TransactionId { get; set; }

    /// <summary>Gets or sets the company that owns the document.</summary>
    public Guid CompanyId { get; set; }

    /// <summary>Gets or sets the other company.</summary>
    public Guid CounterpartyCompanyId { get; set; }

    /// <summary>Gets or sets the side: seller or buyer.</summary>
    public string Side { get; set; } = CorporateIntercompanyVocabulary.SellerSide;

    /// <summary>Gets or sets the document type.</summary>
    public string DocumentType { get; set; } = CorporateIntercompanyVocabulary.SalesInvoice;

    /// <summary>Gets or sets the series.</summary>
    public string SeriesCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the number.</summary>
    public string DocumentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the date.</summary>
    public DateOnly DocumentDate { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the net amount.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the tax amount.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Gets or sets the gross amount.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Gets or sets the lines.</summary>
    public IReadOnlyList<CorporateIntercompanyDocumentLine> Lines { get; set; } = [];

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CorporateIntercompanyVocabulary.StatusIssued;

    /// <summary>Gets or sets the journal entry of an invoice.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
