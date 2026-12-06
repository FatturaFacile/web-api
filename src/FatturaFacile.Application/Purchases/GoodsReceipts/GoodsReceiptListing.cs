// <copyright file="GoodsReceiptListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>
/// Listing rules of the goods receipts: the grid columns.
/// </summary>
public static class GoodsReceiptListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<GoodsReceipt> Columns { get; } = new GridColumnMap<GoodsReceipt>()
        .Add("id", r => r.Id)
        .Add("tenant_id", r => r.TenantId)
        .Add("supplier_id", r => r.SupplierId)
        .Add("purchase_order_id", r => r.PurchaseOrderId)
        .Add("receipt_number", r => r.ReceiptNumber)
        .Add("date", r => r.Date)
        .Add("notes", r => r.Notes)
        .Add("created_at", r => r.CreatedAt)
        .Add("updated_at", r => r.UpdatedAt);
}
