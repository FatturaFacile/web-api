// <copyright file="PickingTaskFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The query-string filters of the picking task list.
/// </summary>
public sealed class PickingTaskFilterQuery
{
    /// <summary>Gets or sets the wave.</summary>
    [FromQuery(Name = "wave_id")]
    public string? WaveId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the operator.</summary>
    [FromQuery(Name = "assigned_user_id")]
    public string? AssignedUserId { get; set; }

    /// <summary>Gets or sets the flag that keeps only the tasks of the caller.</summary>
    [FromQuery(Name = "mine")]
    public string? Mine { get; set; }
}
