// <copyright file="ValuationConfigListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The columns of the valuation configuration grid.
/// </summary>
public static class ValuationConfigListing
{
    /// <summary>
    /// Gets the sortable and filterable columns.
    /// </summary>
    public static GridColumnMap<StockItem> Columns { get; } = new GridColumnMap<StockItem>()
        .Add("item_id", i => i.Id)
        .Add("sku", i => i.Sku)
        .Add("category_id", i => i.CategoryId)
        .Add("item_method", i => i.ValuationMethod);
}
