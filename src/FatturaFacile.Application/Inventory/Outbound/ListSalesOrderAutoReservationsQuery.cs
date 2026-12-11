// <copyright file="ListSalesOrderAutoReservationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// Lists the stock reservation runs of the sales orders, latest first (the legacy "SalesOrderAutoReservationController::index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="WarehouseId">The warehouse to keep.</param>
/// <param name="WarehouseFilterRequested">Whether a warehouse filter was sent.</param>
/// <param name="Status">The status to keep.</param>
public sealed record ListSalesOrderAutoReservationsQuery(GridRequest Grid, Guid? WarehouseId, bool WarehouseFilterRequested, string? Status)
    : IQuery<GridResult<SalesOrderAutoReservationDto>>;
