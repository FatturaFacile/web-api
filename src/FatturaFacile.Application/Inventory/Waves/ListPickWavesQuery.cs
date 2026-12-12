// <copyright file="ListPickWavesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Lists the picking waves, newest first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="WarehouseId">The warehouse to keep.</param>
/// <param name="Status">The status to keep.</param>
public sealed record ListPickWavesQuery(GridRequest Grid, string? WarehouseId, string? Status) : IQuery<GridResult<PickWaveDto>>;
