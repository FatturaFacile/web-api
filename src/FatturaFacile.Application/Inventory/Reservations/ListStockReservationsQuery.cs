// <copyright file="ListStockReservationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// Lists the stock reservations, latest first, with the grid protocol (the legacy "StockReservationController::index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="WarehouseId">The warehouse to keep.</param>
/// <param name="WarehouseFilterRequested">Whether a warehouse filter was sent.</param>
/// <param name="StockItemId">The item to keep.</param>
/// <param name="ItemFilterRequested">Whether an item filter was sent.</param>
/// <param name="Status">The status to keep.</param>
public sealed record ListStockReservationsQuery(GridRequest Grid, Guid? WarehouseId, bool WarehouseFilterRequested, Guid? StockItemId, bool ItemFilterRequested, string? Status)
    : IQuery<GridResult<StockReservationDto>>;
