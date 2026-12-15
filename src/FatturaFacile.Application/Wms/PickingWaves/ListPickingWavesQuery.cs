// <copyright file="ListPickingWavesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Lists picking waves, newest first ("GET /api/v1/wms/picking/waves").</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPickingWavesQuery(GridRequest Grid) : IQuery<GridResult<PickingWaveDto>>
{
    /// <summary>Gets the warehouse filter.</summary>
    public string? WarehouseId { get; init; }

    /// <summary>Gets the status filter.</summary>
    public string? WaveStatus { get; init; }

    /// <summary>Gets the strategy filter.</summary>
    public string? Strategy { get; init; }

    /// <summary>Gets the operator filter.</summary>
    public string? AssignedUserId { get; init; }

    /// <summary>Gets the wave number search.</summary>
    public string? Search { get; init; }
}
