// <copyright file="ListLoadUnitsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Lists the load units, newest first, filtered by warehouse, bin, status, container type and search (Laravel "LoadUnitController::index").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="WarehouseId">The warehouse, as sent.</param>
/// <param name="BinId">The bin, as sent.</param>
/// <param name="Status">The status.</param>
/// <param name="ContainerType">The container type.</param>
/// <param name="Search">Part of the license plate number or the SSCC.</param>
public sealed record ListLoadUnitsQuery(GridRequest Grid, string? WarehouseId, string? BinId, string? Status, string? ContainerType, string? Search)
    : IQuery<GridResult<LoadUnitDto>>;
