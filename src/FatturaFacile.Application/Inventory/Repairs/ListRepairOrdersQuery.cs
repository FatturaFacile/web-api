// <copyright file="ListRepairOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Lists the repair orders, latest received first, with the grid protocol (the legacy "RepairOrderController::index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to keep.</param>
/// <param name="ContactId">The customer to keep.</param>
/// <param name="ContactFilterRequested">Whether a customer filter was sent.</param>
/// <param name="StockSerialNumberId">The serial number to keep.</param>
/// <param name="SerialFilterRequested">Whether a serial number filter was sent.</param>
public sealed record ListRepairOrdersQuery(GridRequest Grid, string? Status, Guid? ContactId, bool ContactFilterRequested, Guid? StockSerialNumberId, bool SerialFilterRequested)
    : IQuery<GridResult<RepairOrderDto>>;
