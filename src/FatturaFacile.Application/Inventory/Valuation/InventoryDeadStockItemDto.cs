// <copyright file="InventoryDeadStockItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// An item that is on hand but has not been consumed within the dead stock period.
/// </summary>
/// <param name="StockItemId">The item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="Quantity">The quantity on hand at the end of the period.</param>
/// <param name="Value">The value of that quantity.</param>
/// <param name="LastConsumedAt">When the item was last consumed (UTC), or <see langword="null"/> when never.</param>
public sealed record InventoryDeadStockItemDto(Guid StockItemId, string Sku, string Name, decimal Quantity, decimal Value, DateTime? LastConsumedAt);
