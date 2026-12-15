// <copyright file="ListScanSyncLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>Lists the offline events, newest first, or the open conflicts, oldest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="ConflictsOnly">Whether only the open conflicts are listed.</param>
public sealed record ListScanSyncLogsQuery(GridRequest Grid, bool ConflictsOnly) : IQuery<GridResult<ScanSyncLogDto>>
{
    /// <summary>Gets the device filter.</summary>
    public string? DeviceId { get; init; }

    /// <summary>Gets the user filter.</summary>
    public string? UserId { get; init; }

    /// <summary>Gets the flow filter.</summary>
    public string? Workflow { get; init; }

    /// <summary>Gets the status filter.</summary>
    public string? SyncStatus { get; init; }

    /// <summary>Gets the start of the period.</summary>
    public DateTime? From { get; init; }

    /// <summary>Gets the end of the period.</summary>
    public DateTime? To { get; init; }
}
