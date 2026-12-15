// <copyright file="ScanSyncLogFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The list filters of offline events.
/// </summary>
public sealed class ScanSyncLogFilterQuery
{
    /// <summary>Gets or sets the device.</summary>
    [FromQuery(Name = "device_id")]
    public string? DeviceId { get; set; }

    /// <summary>Gets or sets the user.</summary>
    [FromQuery(Name = "user_id")]
    public string? UserId { get; set; }

    /// <summary>Gets or sets the flow.</summary>
    [FromQuery(Name = "workflow")]
    public string? Workflow { get; set; }

    /// <summary>Gets or sets the status.</summary>
    [FromQuery(Name = "sync_status")]
    public string? SyncStatus { get; set; }

    /// <summary>Gets or sets the start of the period.</summary>
    [FromQuery(Name = "from")]
    public DateTime? From { get; set; }

    /// <summary>Gets or sets the end of the period.</summary>
    [FromQuery(Name = "to")]
    public DateTime? To { get; set; }
}
