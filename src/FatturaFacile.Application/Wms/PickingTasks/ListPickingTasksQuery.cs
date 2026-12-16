// <copyright file="ListPickingTasksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// Lists the pick tasks of released waves ("GET /api/v1/wms/picking/tasks").
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPickingTasksQuery(GridRequest Grid) : IQuery<GridResult<PickingTaskDto>>
{
    /// <summary>Gets the wave filter.</summary>
    public string? WaveId { get; init; }

    /// <summary>Gets the status filter.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the operator filter.</summary>
    public string? AssignedUserId { get; init; }

    /// <summary>Gets the filter of the tasks assigned to the caller.</summary>
    public string? Mine { get; init; }
}
