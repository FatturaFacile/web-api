// <copyright file="ListStockQuantsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Quants;

/// <summary>
/// Lists the stock records, newest first, with the grid protocol (the legacy "StockQuantController::index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="WarehouseId">The warehouse to keep.</param>
/// <param name="WarehouseFilterRequested">Whether a warehouse filter was sent.</param>
/// <param name="WarehouseBinId">The bin to keep.</param>
/// <param name="BinFilterRequested">Whether a bin filter was sent.</param>
/// <param name="StockItemId">The item to keep.</param>
/// <param name="ItemFilterRequested">Whether an item filter was sent.</param>
/// <param name="LotId">The lot to keep.</param>
/// <param name="LotFilterRequested">Whether a lot filter was sent.</param>
/// <param name="AvailableOnly">Whether to keep only the records with stock not held.</param>
public sealed record ListStockQuantsQuery(
    GridRequest Grid,
    Guid? WarehouseId,
    bool WarehouseFilterRequested,
    Guid? WarehouseBinId,
    bool BinFilterRequested,
    Guid? StockItemId,
    bool ItemFilterRequested,
    Guid? LotId,
    bool LotFilterRequested,
    bool AvailableOnly) : IQuery<GridResult<StockQuantDto>>;
