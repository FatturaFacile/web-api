// <copyright file="ListTasksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Lists the tasks, newest first ("GET /api/v1/wms/tasks").
/// </summary>
/// <param name="Grid">The paging, sorting and filtering of the grid.</param>
/// <param name="WarehouseId">The warehouse filter.</param>
/// <param name="TaskType">The type filter.</param>
/// <param name="Status">The status filter.</param>
/// <param name="AssignedTo">The operator filter.</param>
/// <param name="WaveId">The wave filter.</param>
/// <param name="Search">The text searched in the reference and the notes.</param>
public sealed record ListTasksQuery(GridRequest Grid, string? WarehouseId, string? TaskType, string? Status, string? AssignedTo, string? WaveId, string? Search)
    : IQuery<GridResult<TaskDto>>;
