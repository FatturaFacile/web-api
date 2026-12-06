// <copyright file="QuoteListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Listing rules of the quotes: the grid columns.
/// </summary>
public static class QuoteListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<Quote> Columns { get; } = new GridColumnMap<Quote>()
        .Add("id", q => q.Id)
        .Add("tenant_id", q => q.TenantId)
        .Add("contact_id", q => q.ContactId)
        .Add("quote_number", q => q.QuoteNumber)
        .Add("date", q => q.Date)
        .Add("valid_until", q => q.ValidUntil)
        .Add("currency", q => q.Currency)
        .Add("subtotal", q => q.Subtotal)
        .Add("discount_amount", q => q.DiscountAmount)
        .Add("total_net", q => q.TotalNet)
        .Add("total_tax", q => q.TotalTax)
        .Add("total_gross", q => q.TotalGross)
        .Add("status", q => q.Status)
        .Add("notes", q => q.Notes)
        .Add("custom_text", q => q.CustomText)
        .Add("signed_at", q => q.SignedAt)
        .Add("signed_by", q => q.SignedBy)
        .Add("price_list_id", q => q.PriceListId)
        .Add("payment_terms", q => q.PaymentTerms)
        .Add("shipping_terms", q => q.ShippingTerms)
        .Add("revision_number", q => q.RevisionNumber)
        .Add("converted_to_order_id", q => q.ConvertedToOrderId)
        .Add("revision_of_quote_id", q => q.RevisionOfQuoteId)
        .Add("quote_group_uuid", q => q.QuoteGroupUuid)
        .Add("is_current_revision", q => q.IsCurrentRevision)
        .Add("allow_optional_selection", q => q.AllowOptionalSelection)
        .Add("created_at", q => q.CreatedAt)
        .Add("updated_at", q => q.UpdatedAt);
}
