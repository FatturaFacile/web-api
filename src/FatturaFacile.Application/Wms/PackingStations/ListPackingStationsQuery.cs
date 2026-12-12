// <copyright file="ListPackingStationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Lists the packing stations ("GET /api/v1/wms/packing/stations").
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and grid values.</param>
/// <param name="WarehouseId">Only the stations of this warehouse.</param>
/// <param name="IsActive">Only the active or the inactive stations.</param>
/// <param name="Search">Text found in the code or the name.</param>
public sealed record ListPackingStationsQuery(GridRequest Grid, string? WarehouseId, string? IsActive, string? Search) : IQuery<GridResult<PackingStationDto>>;
