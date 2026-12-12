// <copyright file="PickingCartGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// The columns of the picking cart grid.
/// </summary>
public static class PickingCartGridColumns
{
    /// <summary>Gets the sortable and filterable columns.</summary>
    public static GridColumnMap<PickingCart> Map { get; } = new GridColumnMap<PickingCart>()
        .Add("id", c => c.Id)
        .Add("warehouse_id", c => c.WarehouseId)
        .Add("code", c => c.Code)
        .Add("barcode", c => c.Barcode)
        .Add("slot_count", c => c.SlotCount)
        .Add("status", c => c.Status)
        .Add("created_at", c => c.CreatedAt);
}
