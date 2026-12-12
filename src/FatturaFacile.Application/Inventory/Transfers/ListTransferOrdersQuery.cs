// <copyright file="ListTransferOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Lists the transfer orders, newest first, with the grid protocol (the legacy "TransferOrderController::index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to keep.</param>
/// <param name="WarehouseId">The warehouse the orders leave from or go to.</param>
/// <param name="WarehouseFilterRequested">Whether a warehouse filter was sent.</param>
public sealed record ListTransferOrdersQuery(GridRequest Grid, string? Status, Guid? WarehouseId, bool WarehouseFilterRequested)
    : IQuery<GridResult<TransferOrderDto>>;
