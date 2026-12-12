// <copyright file="ScannerDeviceGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// The columns of the scanning device grid.
/// </summary>
public static class ScannerDeviceGridColumns
{
    /// <summary>Gets the sortable and filterable columns.</summary>
    public static GridColumnMap<ScannerDevice> Map { get; } = new GridColumnMap<ScannerDevice>()
        .Add("id", d => d.Id)
        .Add("device_uid", d => d.DeviceUid)
        .Add("name", d => d.Name)
        .Add("vendor_driver", d => d.VendorDriver)
        .Add("status", d => d.Status)
        .Add("warehouse_id", d => d.WarehouseId)
        .Add("profile_id", d => d.ProfileId)
        .Add("last_heartbeat_at", d => d.LastHeartbeatAt)
        .Add("created_at", d => d.CreatedAt);
}
