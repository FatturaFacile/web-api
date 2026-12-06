// <copyright file="PassiveInvoiceListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Listing rules of the received documents: the grid columns.
/// </summary>
public static class PassiveInvoiceListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<PassiveInvoice> Columns { get; } = new GridColumnMap<PassiveInvoice>()
        .Add("id", i => i.Id)
        .Add("tenant_id", i => i.TenantId)
        .Add("supplier_id", i => i.SupplierId)
        .Add("invoice_number", i => i.InvoiceNumber)
        .Add("date", i => i.Date)
        .Add("due_date", i => i.DueDate)
        .Add("total_amount", i => i.TotalAmount)
        .Add("currency", i => i.Currency)
        .Add("is_reconciled", i => i.IsReconciled)
        .Add("document_type", i => i.DocumentType)
        .Add("total_net", i => i.TotalNet)
        .Add("total_tax", i => i.TotalTax)
        .Add("payment_status", i => i.PaymentStatus)
        .Add("total_paid", i => i.TotalPaid)
        .Add("sdi_file_name", i => i.SdiFileName)
        .Add("cost_account_id", i => i.CostAccountId)
        .Add("approval_status", i => i.ApprovalStatus)
        .Add("purchase_order_id", i => i.PurchaseOrderId)
        .Add("match_status", i => i.MatchStatus)
        .Add("created_at", i => i.CreatedAt)
        .Add("updated_at", i => i.UpdatedAt);
}
