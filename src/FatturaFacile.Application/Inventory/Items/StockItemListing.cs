// <copyright file="StockItemListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// The columns of the stock item list a grid request can filter and sort on.
/// </summary>
public static class StockItemListing
{
    /// <summary>
    /// Gets the column map.
    /// </summary>
    public static GridColumnMap<StockItem> Columns { get; } = new GridColumnMap<StockItem>()
        .Add("id", i => i.Id)
        .Add("category_id", i => i.CategoryId)
        .Add("sku", i => i.Sku)
        .Add("name", i => i.Name)
        .Add("uom", i => i.Uom)
        .Add("barcode_ean13", i => i.BarcodeEan13)
        .Add("tracking_type", i => i.TrackingType)
        .Add("standard_cost", i => (double)i.StandardCost)
        .Add("abc_class", i => i.AbcClass)
        .Add("is_active", i => i.IsActive)
        .Add("created_at", i => i.CreatedAt);
}
