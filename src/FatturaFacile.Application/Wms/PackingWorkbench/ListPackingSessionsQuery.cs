// <copyright file="ListPackingSessionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Lists the packing sessions, latest first ("GET /api/v1/wms/packing/sessions").
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPackingSessionsQuery(GridRequest Grid) : IQuery<GridResult<PackingSessionDto>>
{
    /// <summary>Gets the status filter.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the wave filter.</summary>
    public string? WaveId { get; init; }
}
