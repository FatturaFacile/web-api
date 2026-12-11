// <copyright file="ListStockMovementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Movements;

/// <summary>
/// Lists the stock movements, newest first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="StockItemId">The item filter.</param>
/// <param name="StockItemRequested">Whether the client sent the item filter.</param>
/// <param name="WarehouseId">The warehouse filter.</param>
/// <param name="WarehouseRequested">Whether the client sent the warehouse filter.</param>
/// <param name="MovementType">The movement type filter.</param>
public sealed record ListStockMovementsQuery(GridRequest Grid, Guid? StockItemId, bool StockItemRequested, Guid? WarehouseId, bool WarehouseRequested, string? MovementType)
    : IQuery<GridResult<StockMovementDto>>;
