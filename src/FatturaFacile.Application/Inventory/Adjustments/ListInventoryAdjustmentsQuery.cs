// <copyright file="ListInventoryAdjustmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Lists the stock adjustments, newest first (grid protocol).
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="WarehouseId">The warehouse to limit the list to.</param>
/// <param name="WarehouseFilterRequested">Whether the request filters by warehouse; a malformed identifier matches nothing.</param>
/// <param name="Status">The status to limit the list to.</param>
public sealed record ListInventoryAdjustmentsQuery(GridRequest Grid, Guid? WarehouseId, bool WarehouseFilterRequested, string? Status) : IQuery<GridResult<InventoryAdjustmentDto>>;
