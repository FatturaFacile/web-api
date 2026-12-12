// <copyright file="DockAppointmentFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The optional filters of the dock appointment listing, bound from the query string.
/// </summary>
public sealed class DockAppointmentFilterQuery
{
    /// <summary>Gets or sets the warehouse to keep.</summary>
    [FromQuery(Name = "warehouse_id")]
    public string? WarehouseId { get; set; }

    /// <summary>Gets or sets the door to keep.</summary>
    [FromQuery(Name = "dock_door_id")]
    public string? DockDoorId { get; set; }

    /// <summary>Gets or sets the direction to keep ("inbound" or "outbound").</summary>
    [FromQuery(Name = "direction")]
    public string? Direction { get; set; }

    /// <summary>Gets or sets the status to keep.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the first day ("yyyy-MM-dd") a slot starts on.</summary>
    [FromQuery(Name = "from")]
    public string? From { get; set; }

    /// <summary>Gets or sets the last day ("yyyy-MM-dd") a slot starts on.</summary>
    [FromQuery(Name = "to")]
    public string? To { get; set; }

    /// <summary>Gets or sets part of the carrier name or the reference.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }
}
