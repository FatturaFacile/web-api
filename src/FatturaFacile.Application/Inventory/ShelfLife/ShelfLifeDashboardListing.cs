// <copyright file="ShelfLifeDashboardListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The columns of the grid of the shelf-life dashboard.
/// </summary>
public static class ShelfLifeDashboardListing
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and list the values of.
    /// </summary>
    public static GridColumnMap<ShelfLifeStockRow> Columns { get; } = new GridColumnMap<ShelfLifeStockRow>()
        .Add("quant_id", r => r.QuantId)
        .Add("lot_id", r => r.LotId)
        .Add("lot_number", r => r.LotNumber)
        .Add("stock_item_id", r => r.StockItemId)
        .Add("sku", r => r.Sku)
        .Add("item_name", r => r.ItemName)
        .Add("warehouse_id", r => r.WarehouseId)
        .Add("warehouse_name", r => r.WarehouseName)
        .Add("bin_id", r => r.BinId)
        .Add("bin_code", r => r.BinCode)
        .Add("zone_type", r => r.ZoneType)
        .Add("quantity_on_hand", r => r.QuantityOnHand)
        .Add("quantity_reserved", r => r.QuantityReserved)
        .Add("compliance_status", r => r.ComplianceStatus);
}
