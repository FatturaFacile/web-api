// <copyright file="SbcReverseLogisticsReturnListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.ReverseReturns;

/// <summary>
/// Listing rules of the reverse logistics return records: the grid columns and the order.
/// </summary>
public sealed class SbcReverseLogisticsReturnListing : ISbcListing<SbcReverseLogisticsReturn>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcReverseLogisticsReturn> Columns { get; } = new GridColumnMap<SbcReverseLogisticsReturn>()
        .Add("id", e => e.Id)
        .Add("dossier_id", e => e.DossierId)
        .Add("original_invoice_id", e => e.OriginalInvoiceId)
        .Add("credit_note_document_id", e => e.CreditNoteDocumentId)
        .Add("rma_number", e => e.RmaNumber)
        .Add("return_reason", e => e.ReturnReason)
        .Add("is_advance_cross_shipping", e => e.IsAdvanceCrossShipping)
        .Add("replacement_shipment_ref", e => e.ReplacementShipmentRef)
        .Add("b_stock_grade", e => e.BStockGrade)
        .Add("inventory_disposition", e => e.InventoryDisposition)
        .Add("original_invoice_date", e => e.OriginalInvoiceDate)
        .Add("days_since_invoice", e => e.DaysSinceInvoice)
        .Add("art26_dpr633_72_vat_recoverable", e => e.Art26Dpr63372VatRecoverable)
        .Add("art26_compliance_note", e => e.Art26ComplianceNote)
        .Add("return_net_amount", e => e.ReturnNetAmount)
        .Add("return_vat_amount", e => e.ReturnVatAmount)
        .Add("credit_note_gross_amount", e => e.CreditNoteGrossAmount)
        .Add("currency", e => e.Currency)
        .Add("status", e => e.Status)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcReverseLogisticsReturn> Order(IQueryable<SbcReverseLogisticsReturn> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
