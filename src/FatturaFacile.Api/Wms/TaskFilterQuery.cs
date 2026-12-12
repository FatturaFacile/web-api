// <copyright file="TaskFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The filters of the task list.
/// </summary>
public sealed class TaskFilterQuery
{
    /// <summary>Gets the warehouse.</summary>
    [FromQuery(Name = "warehouse_id")]
    public string? WarehouseId { get; init; }

    /// <summary>Gets the kind of task.</summary>
    [FromQuery(Name = "task_type")]
    public string? TaskType { get; init; }

    /// <summary>Gets the status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; init; }

    /// <summary>Gets the operator.</summary>
    [FromQuery(Name = "assigned_to")]
    public string? AssignedTo { get; init; }

    /// <summary>Gets the wave.</summary>
    [FromQuery(Name = "wave_id")]
    public string? WaveId { get; init; }

    /// <summary>Gets the searched text.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; init; }
}
