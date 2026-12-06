// <copyright file="GoodsReceiptListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The grid columns of the goods receipts list (filter, sort and column values).
/// </summary>
public static class GoodsReceiptListing
{
    /// <summary>
    /// Gets the columns of the list.
    /// </summary>
    public static GridColumnMap<PurchaseReceipt> Columns { get; } = new GridColumnMap<PurchaseReceipt>()
        .Add("id", r => r.Id)
        .Add("receipt_number", r => r.ReceiptNumber)
        .Add("purchase_order_id", r => r.PurchaseOrderId)
        .Add("supplier_delivery_note_ref", r => r.SupplierDeliveryNoteRef)
        .Add("received_date", r => r.ReceivedDate)
        .Add("received_by_user_id", r => r.ReceivedByUserId)
        .Add("warehouse_id", r => r.WarehouseId)
        .Add("inspection_required", r => r.InspectionRequired)
        .Add("inspection_status", r => r.InspectionStatus)
        .Add("inspected_at", r => r.InspectedAt)
        .Add("landed_cost_amount", r => (double)r.LandedCostAmount)
        .Add("created_at", r => r.CreatedAt);
}
