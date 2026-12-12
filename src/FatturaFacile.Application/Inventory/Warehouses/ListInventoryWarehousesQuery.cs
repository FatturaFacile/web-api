// <copyright file="ListInventoryWarehousesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Lists the warehouses with their zones (the legacy "WarehouseController::index"), ordered by code.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Type">The warehouse type to keep.</param>
/// <param name="IsActive">Keeps the active (or inactive) warehouses.</param>
public sealed record ListInventoryWarehousesQuery(GridRequest Grid, string? Type, bool? IsActive) : IQuery<GridResult<WarehouseDetailDto>>;
