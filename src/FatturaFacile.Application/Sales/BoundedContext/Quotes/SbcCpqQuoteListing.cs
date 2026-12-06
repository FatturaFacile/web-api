// <copyright file="SbcCpqQuoteListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Quotes;

/// <summary>
/// Listing rules of the CPQ quote records: the grid columns and the order.
/// </summary>
public sealed class SbcCpqQuoteListing : ISbcListing<SbcCpqQuote>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcCpqQuote> Columns { get; } = new GridColumnMap<SbcCpqQuote>()
        .Add("id", e => e.Id)
        .Add("parent_quote_id", e => e.ParentQuoteId)
        .Add("dossier_id", e => e.DossierId)
        .Add("opportunity_id", e => e.OpportunityId)
        .Add("quote_number", e => e.QuoteNumber)
        .Add("version_number", e => e.VersionNumber)
        .Add("title", e => e.Title)
        .Add("valid_until", e => e.ValidUntil)
        .Add("currency", e => e.Currency)
        .Add("payment_terms_code", e => e.PaymentTermsCode)
        .Add("total_net", e => e.TotalNet)
        .Add("total_tax", e => e.TotalTax)
        .Add("total_gross", e => e.TotalGross)
        .Add("signature_standard", e => e.SignatureStandard)
        .Add("signature_status", e => e.SignatureStatus)
        .Add("converted_order_id", e => e.ConvertedOrderId)
        .Add("converted_invoice_id", e => e.ConvertedInvoiceId)
        .Add("status", e => e.Status)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcCpqQuote> Order(IQueryable<SbcCpqQuote> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
