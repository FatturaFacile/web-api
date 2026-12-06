// <copyright file="PurchaseSuggestionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// A suggestion to buy an item (Laravel "PurchaseSuggestionResource").
/// </summary>
/// <param name="Id">The suggestion.</param>
/// <param name="Source">The demand source (reorder_rule, mrp or sales_order_line).</param>
/// <param name="SourceId">The record of the source.</param>
/// <param name="StockItemId">The stock item to buy.</param>
/// <param name="WarehouseId">The warehouse that needs the item.</param>
/// <param name="SupplierId">The supplier of the best offer.</param>
/// <param name="SupplierCatalogId">The catalogue entry of the best offer.</param>
/// <param name="Description">The description of the item.</param>
/// <param name="Quantity">The quantity to buy, with four decimals.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="UnitPrice">The unit price of the best offer, with four decimals.</param>
/// <param name="RequiredByDate">The day the goods are needed.</param>
/// <param name="Status">The status (open, converted or dismissed).</param>
/// <param name="PurchaseOrderId">The purchase order the suggestion was converted to.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]
public sealed record PurchaseSuggestionDto(
    Guid Id,
    string Source,
    string? SourceId,
    Guid? StockItemId,
    Guid? WarehouseId,
    Guid? SupplierId,
    Guid? SupplierCatalogId,
    string Description,
    string Quantity,
    string Uom,
    string? UnitPrice,
    DateOnly? RequiredByDate,
    string Status,
    Guid? PurchaseOrderId);
