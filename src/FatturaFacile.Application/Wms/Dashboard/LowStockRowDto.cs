// <copyright file="LowStockRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// An item whose available stock in a warehouse is at or below its reorder point.
/// </summary>
/// <param name="StockItemId">The item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="WarehouseName">The name of the warehouse.</param>
/// <param name="Available">The available quantity (on hand less reserved), four decimals.</param>
/// <param name="ReorderPoint">The reorder point, four decimals.</param>
/// <param name="MinStockLevel">The minimum level, four decimals.</param>
/// <param name="Level">"critical" at or below the minimum level, "low" otherwise.</param>
public sealed record LowStockRowDto(Guid StockItemId, string Sku, string Name, Guid WarehouseId, string? WarehouseName, string Available, string ReorderPoint, string MinStockLevel, string Level);
