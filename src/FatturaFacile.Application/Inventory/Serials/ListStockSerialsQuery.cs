// <copyright file="ListStockSerialsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Lists the serial numbers, newest first, with the grid protocol (the legacy "StockSerialController::index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="StockItemId">The item to keep.</param>
/// <param name="ItemFilterRequested">Whether an item filter was sent.</param>
/// <param name="LotId">The lot to keep.</param>
/// <param name="LotFilterRequested">Whether a lot filter was sent.</param>
/// <param name="Status">The lifecycle status to keep.</param>
/// <param name="ComplianceStatus">The compliance status to keep ("released" also keeps the serial numbers never restricted).</param>
/// <param name="WarehouseId">The warehouse to keep.</param>
/// <param name="WarehouseFilterRequested">Whether a warehouse filter was sent.</param>
/// <param name="CustomerId">The customer to keep.</param>
/// <param name="CustomerFilterRequested">Whether a customer filter was sent.</param>
/// <param name="WarrantyActive">Keeps the serial numbers whose warranty covers today (true) or does not (false); null keeps all.</param>
/// <param name="Search">The text to look for in the serial number, the SKU and the name of the item.</param>
public sealed record ListStockSerialsQuery(
    GridRequest Grid,
    Guid? StockItemId,
    bool ItemFilterRequested,
    Guid? LotId,
    bool LotFilterRequested,
    string? Status,
    string? ComplianceStatus,
    Guid? WarehouseId,
    bool WarehouseFilterRequested,
    Guid? CustomerId,
    bool CustomerFilterRequested,
    bool? WarrantyActive,
    string? Search) : IQuery<GridResult<StockSerialDto>>;
