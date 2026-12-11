// <copyright file="ListInventoryPeriodClosingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Lists the inventory closings, newest period first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Period">The period to keep, if any.</param>
/// <param name="WarehouseId">The warehouse to keep, if any.</param>
/// <param name="WarehouseFilterRequested">Whether a warehouse filter was sent.</param>
/// <param name="Status">The status to keep, if any.</param>
public sealed record ListInventoryPeriodClosingsQuery(GridRequest Grid, string? Period, Guid? WarehouseId, bool WarehouseFilterRequested, string? Status)
    : IQuery<GridResult<InventoryPeriodClosingDto>>;
