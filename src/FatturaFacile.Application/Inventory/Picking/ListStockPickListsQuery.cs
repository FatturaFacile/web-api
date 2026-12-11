// <copyright file="ListStockPickListsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Lists the pick lists, newest first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="WarehouseId">The warehouse to keep, if any.</param>
/// <param name="WarehouseFilterRequested">Whether a warehouse filter was sent.</param>
/// <param name="Status">The status to keep, if any.</param>
public sealed record ListStockPickListsQuery(GridRequest Grid, Guid? WarehouseId, bool WarehouseFilterRequested, string? Status) : IQuery<GridResult<StockPickListDto>>;
