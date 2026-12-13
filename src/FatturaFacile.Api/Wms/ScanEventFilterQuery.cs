// <copyright file="ScanEventFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The list filters of scan events.
/// </summary>
public sealed class ScanEventFilterQuery
{
    /// <summary>Gets or sets the device.</summary>
    [FromQuery(Name = "device_id")]
    public string? DeviceId { get; set; }

    /// <summary>Gets or sets the warehouse.</summary>
    [FromQuery(Name = "warehouse_id")]
    public string? WarehouseId { get; set; }

    /// <summary>Gets or sets the user.</summary>
    [FromQuery(Name = "user_id")]
    public string? UserId { get; set; }

    /// <summary>Gets or sets the flow.</summary>
    [FromQuery(Name = "workflow")]
    public string? Workflow { get; set; }

    /// <summary>Gets or sets the signal.</summary>
    [FromQuery(Name = "signal")]
    public string? Signal { get; set; }

    /// <summary>Gets or sets the search text.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }

    /// <summary>Gets or sets the start of the period.</summary>
    [FromQuery(Name = "from")]
    public DateTime? From { get; set; }

    /// <summary>Gets or sets the end of the period.</summary>
    [FromQuery(Name = "to")]
    public DateTime? To { get; set; }
}
