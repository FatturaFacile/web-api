// <copyright file="GoodsReceiptGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.GoodsReceiving;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// The columns of the goods receipt grid.
/// </summary>
public static class GoodsReceiptGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<GoodsReceivingReceipt> Map { get; } = new GridColumnMap<GoodsReceivingReceipt>()
        .Add("id", r => r.Id)
        .Add("receipt_number", r => r.ReceiptNumber)
        .Add("supplier_ddt_number", r => r.SupplierDdtNumber)
        .Add("status", r => r.Status)
        .Add("package_condition", r => r.PackageCondition)
        .Add("supplier_id", r => r.SupplierId)
        .Add("warehouse_id", r => r.WarehouseId)
        .Add("physical_arrival_date", r => r.PhysicalArrivalDate)
        .Add("created_at", r => r.CreatedAt);
}
