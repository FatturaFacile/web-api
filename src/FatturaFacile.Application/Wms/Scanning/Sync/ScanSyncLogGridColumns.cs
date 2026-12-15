// <copyright file="ScanSyncLogGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>The columns of the sync log grid.</summary>
public static class ScanSyncLogGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<WmsScanSyncLog> Map { get; } = new GridColumnMap<WmsScanSyncLog>()
        .Add("id", l => l.Id)
        .Add("device_uid", l => l.DeviceUid)
        .Add("workflow", l => l.Workflow)
        .Add("status", l => l.Status)
        .Add("conflict_code", l => l.ConflictCode)
        .Add("sequence_number", l => l.SequenceNumber)
        .Add("scanned_at", l => l.ScannedAt);
}
