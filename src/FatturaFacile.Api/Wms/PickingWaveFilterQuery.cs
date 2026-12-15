// <copyright file="PickingWaveFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The list filters of picking waves.
/// </summary>
public sealed class PickingWaveFilterQuery
{
    /// <summary>Gets or sets the warehouse.</summary>
    [FromQuery(Name = "warehouse_id")]
    public string? WarehouseId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    [FromQuery(Name = "wave_status")]
    public string? WaveStatus { get; set; }

    /// <summary>Gets or sets the strategy.</summary>
    [FromQuery(Name = "strategy")]
    public string? Strategy { get; set; }

    /// <summary>Gets or sets the operator.</summary>
    [FromQuery(Name = "assigned_user_id")]
    public string? AssignedUserId { get; set; }

    /// <summary>Gets or sets the wave number search.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }
}
