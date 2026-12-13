// <copyright file="ScanEventGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The grid columns of scan events.
/// </summary>
public static class ScanEventGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<WmsScanEvent> Map { get; } = new GridColumnMap<WmsScanEvent>()
        .Add("id", e => e.Id)
        .Add("workflow", e => e.Workflow)
        .Add("operation", e => e.Operation)
        .Add("signal", e => e.Signal)
        .Add("raw_scan", e => e.RawScan)
        .Add("warehouse_id", e => e.WarehouseId)
        .Add("device_id", e => e.DeviceId)
        .Add("user_id", e => e.UserId)
        .Add("scanned_at", e => e.ScannedAt);
}
