// <copyright file="ItemProfileGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Wms.ItemProfiles;

/// <summary>
/// The columns of the item profile grid, read from the stock item.
/// </summary>
public static class ItemProfileGridColumns
{
    /// <summary>Gets the sortable and filterable columns.</summary>
    public static GridColumnMap<StockItem> Map { get; } = new GridColumnMap<StockItem>()
        .Add("stock_item_id", i => i.Id)
        .Add("sku", i => i.Sku)
        .Add("name", i => i.Name)
        .Add("weight_kg", i => i.WeightKg)
        .Add("volume_m3", i => i.VolumeM3);
}
