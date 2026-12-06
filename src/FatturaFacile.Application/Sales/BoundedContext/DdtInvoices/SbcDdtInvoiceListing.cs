// <copyright file="SbcDdtInvoiceListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.DdtInvoices;

/// <summary>
/// Listing rules of the DDT, invoice or credit note records: the grid columns and the order.
/// </summary>
public sealed class SbcDdtInvoiceListing : ISbcListing<SbcDdtInvoice>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcDdtInvoice> Columns { get; } = new GridColumnMap<SbcDdtInvoice>()
        .Add("id", e => e.Id)
        .Add("dossier_id", e => e.DossierId)
        .Add("sales_order_id", e => e.SalesOrderId)
        .Add("related_document_id", e => e.RelatedDocumentId)
        .Add("document_kind", e => e.DocumentKind)
        .Add("document_number", e => e.DocumentNumber)
        .Add("sdi_doc_type", e => e.SdiDocType)
        .Add("qr_bill_reference", e => e.QrBillReference)
        .Add("is_drop_shipping", e => e.IsDropShipping)
        .Add("drop_ship_supplier_name", e => e.DropShipSupplierName)
        .Add("currency", e => e.Currency)
        .Add("total_net", e => e.TotalNet)
        .Add("total_tax", e => e.TotalTax)
        .Add("total_gross", e => e.TotalGross)
        .Add("issue_date", e => e.IssueDate)
        .Add("status", e => e.Status)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcDdtInvoice> Order(IQueryable<SbcDdtInvoice> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
