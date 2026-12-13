// <copyright file="ListScanEventsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Lists logged scans, newest first.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListScanEventsQuery(GridRequest Grid) : IQuery<GridResult<ScanEventDto>>
{
    /// <summary>Gets the device filter.</summary>
    public string? DeviceId { get; init; }

    /// <summary>Gets the warehouse filter.</summary>
    public string? WarehouseId { get; init; }

    /// <summary>Gets the user filter.</summary>
    public string? UserId { get; init; }

    /// <summary>Gets the flow filter.</summary>
    public string? Workflow { get; init; }

    /// <summary>Gets the signal filter.</summary>
    public string? Signal { get; init; }

    /// <summary>Gets the search text.</summary>
    public string? Search { get; init; }

    /// <summary>Gets the start of the period.</summary>
    public DateTime? From { get; init; }

    /// <summary>Gets the end of the period.</summary>
    public DateTime? To { get; init; }
}
