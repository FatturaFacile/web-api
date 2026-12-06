// <copyright file="PurchaseSuggestionListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// The columns of the purchase suggestion list that the grid protocol can sort, filter and enumerate. Quantities and prices are
/// compared as doubles because SQLite cannot order or compare decimals.
/// </summary>
public static class PurchaseSuggestionListing
{
    /// <summary>
    /// Gets the grid columns of the purchase suggestion list.
    /// </summary>
    public static GridColumnMap<PurchaseSuggestion> Columns { get; } = new GridColumnMap<PurchaseSuggestion>()
        .Add("id", s => s.Id)
        .Add("source", s => s.Source)
        .Add("source_id", s => s.SourceId)
        .Add("stock_item_id", s => s.StockItemId)
        .Add("warehouse_id", s => s.WarehouseId)
        .Add("supplier_id", s => s.SupplierId)
        .Add("supplier_catalog_id", s => s.SupplierCatalogId)
        .Add("description", s => s.Description)
        .Add("quantity", s => (double)s.Quantity)
        .Add("uom", s => s.Uom)
        .Add("unit_price", s => (double?)s.UnitPrice)
        .Add("required_by_date", s => s.RequiredByDate)
        .Add("status", s => s.Status)
        .Add("purchase_order_id", s => s.PurchaseOrderId)
        .Add("created_at", s => s.CreatedAt);
}
