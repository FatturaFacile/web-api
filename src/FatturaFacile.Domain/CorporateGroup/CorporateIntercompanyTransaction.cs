// <copyright file="CorporateIntercompanyTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CorporateGroup;

/// <summary>An operation between two companies of the tenant, booked on both sides (table "intercompany_transactions").</summary>
/// <remarks>Not the tenant-to-tenant links of the intercompany module: both companies belong to one tenant.</remarks>
public sealed class CorporateIntercompanyTransaction : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the selling company.</summary>
    public Guid SellerCompanyId { get; set; }

    /// <summary>Gets or sets the buying company.</summary>
    public Guid BuyerCompanyId { get; set; }

    /// <summary>Gets or sets the reference.</summary>
    public string Reference { get; set; } = string.Empty;

    /// <summary>Gets or sets the type.</summary>
    public string TransactionType { get; set; } = CorporateIntercompanyVocabulary.Goods;

    /// <summary>Gets or sets the date.</summary>
    public DateOnly TransactionDate { get; set; }

    /// <summary>Gets or sets the currency of both companies.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the net amount.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the tax amount.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Gets or sets the gross amount.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CorporateIntercompanyVocabulary.StatusPosted;

    /// <summary>Gets or sets the journal entry of the seller.</summary>
    public Guid? SellerJournalEntryId { get; set; }

    /// <summary>Gets or sets the journal entry of the buyer.</summary>
    public Guid? BuyerJournalEntryId { get; set; }

    /// <summary>Gets or sets the date the journal entries were reversed on.</summary>
    public DateOnly? CancelledOn { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
