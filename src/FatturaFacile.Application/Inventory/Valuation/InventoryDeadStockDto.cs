// <copyright file="InventoryDeadStockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The dead stock of the inventory KPIs.
/// </summary>
/// <param name="Days">The number of days without consumption that makes stock dead.</param>
/// <param name="ItemsCount">The number of dead items.</param>
/// <param name="Value">The value of the dead items.</param>
/// <param name="Items">The dead items ordered by SKU.</param>
public sealed record InventoryDeadStockDto(int Days, int ItemsCount, decimal Value, IReadOnlyList<InventoryDeadStockItemDto> Items);
