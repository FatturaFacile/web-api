// <copyright file="ListWarehousesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Lists the warehouses of the tenant ("GET /api/v1/settings/branches"), ordered by name, through the grid engine.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListWarehousesQuery(GridRequest Grid) : IQuery<GridResult<WarehouseDto>>;
