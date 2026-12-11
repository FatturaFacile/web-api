// <copyright file="StockSerialListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// The columns of the grid of the serial numbers.
/// </summary>
public static class StockSerialListing
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and list the values of.
    /// </summary>
    public static GridColumnMap<StockSerialNumber> Columns { get; } = new GridColumnMap<StockSerialNumber>()
        .Add("id", s => s.Id)
        .Add("stock_item_id", s => s.StockItemId)
        .Add("lot_id", s => s.LotId)
        .Add("serial_number", s => s.SerialNumber)
        .Add("status", s => s.Status)
        .Add("compliance_status", s => s.ComplianceStatus)
        .Add("current_warehouse_id", s => s.CurrentWarehouseId)
        .Add("current_warehouse_bin_id", s => s.CurrentWarehouseBinId)
        .Add("warranty_start_date", s => s.WarrantyStartDate)
        .Add("warranty_end_date", s => s.WarrantyEndDate)
        .Add("customer_id", s => s.ContactId)
        .Add("purchase_date", s => s.PurchaseDate)
        .Add("created_at", s => s.CreatedAt);
}
