// <copyright file="ShelfLifeFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The filters of the shelf-life dashboard.
/// </summary>
/// <param name="TrafficLight">The traffic-light class to keep.</param>
/// <param name="WarehouseId">The warehouse to keep.</param>
/// <param name="StockItemId">The item to keep.</param>
/// <param name="Status">The compliance status of the lot to keep.</param>
/// <param name="Search">The text to look for in the lot number, item name and SKU.</param>
public sealed record ShelfLifeFilter(string? TrafficLight, Guid? WarehouseId, Guid? StockItemId, string? Status, string? Search);
