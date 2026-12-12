// <copyright file="ListWavesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Lists the WMS waves, newest first, filtered by warehouse and status (Laravel "WaveController::index").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="WarehouseId">The warehouse, as sent.</param>
/// <param name="Status">The status.</param>
public sealed record ListWavesQuery(GridRequest Grid, string? WarehouseId, string? Status) : IQuery<GridResult<WaveDto>>;
