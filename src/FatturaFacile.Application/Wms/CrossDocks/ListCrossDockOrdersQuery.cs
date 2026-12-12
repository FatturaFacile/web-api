// <copyright file="ListCrossDockOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Lists the cross-dock orders, latest first ("GET /api/v1/wms/cross-dock-orders").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Status">The status.</param>
/// <param name="Search">The text searched in the number and the references.</param>
public sealed record ListCrossDockOrdersQuery(GridRequest Grid, string? WarehouseId, string? Status, string? Search) : IQuery<GridResult<CrossDockOrderDto>>;
