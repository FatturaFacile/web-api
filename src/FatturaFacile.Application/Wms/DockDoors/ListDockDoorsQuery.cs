// <copyright file="ListDockDoorsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Lists the dock doors by code, filtered by warehouse, direction, state and search (Laravel "DockDoorController::index").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="WarehouseId">The warehouse, as sent.</param>
/// <param name="Direction">The direction.</param>
/// <param name="IsActive">The state, as sent ("true", "false", "1" or "0").</param>
/// <param name="Search">Part of the code or the name.</param>
public sealed record ListDockDoorsQuery(GridRequest Grid, string? WarehouseId, string? Direction, string? IsActive, string? Search)
    : IQuery<GridResult<DockDoorDto>>;
