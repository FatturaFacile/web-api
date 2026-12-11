// <copyright file="StockQuantListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Quants;

/// <summary>
/// The columns of the grid of the stock records.
/// </summary>
public static class StockQuantListing
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and list the values of.
    /// </summary>
    public static GridColumnMap<StockQuant> Columns { get; } = new GridColumnMap<StockQuant>()
        .Add("id", q => q.Id)
        .Add("warehouse_bin_id", q => q.WarehouseBinId)
        .Add("stock_item_id", q => q.StockItemId)
        .Add("lot_id", q => q.LotId)
        .Add("quantity", q => q.QuantityOnHand)
        .Add("reserved_quantity", q => q.QuantityReserved)
        .Add("created_at", q => q.CreatedAt);
}
