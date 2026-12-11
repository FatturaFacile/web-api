// <copyright file="StockMovementListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Movements;

/// <summary>
/// The columns of the stock movement grid.
/// </summary>
public static class StockMovementListing
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<StockMovement> Columns { get; } = new GridColumnMap<StockMovement>()
        .Add("id", m => m.Id)
        .Add("warehouse_id", m => m.WarehouseId)
        .Add("stock_item_id", m => m.StockItemId)
        .Add("movement_type", m => m.MovementType)
        .Add("quantity", m => (double)m.Quantity)
        .Add("unit_cost", m => (double)m.UnitCost)
        .Add("total_valuation", m => (double)m.TotalValuation)
        .Add("lot_id", m => m.LotId)
        .Add("reference_type", m => m.OriginDocumentType)
        .Add("created_at", m => m.CreatedAt);
}
