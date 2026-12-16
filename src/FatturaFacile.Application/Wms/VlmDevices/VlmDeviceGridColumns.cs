// <copyright file="VlmDeviceGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// The columns of the lift grid.
/// </summary>
public static class VlmDeviceGridColumns
{
    /// <summary>Gets the sortable and filterable columns.</summary>
    public static GridColumnMap<VlmDevice> Map { get; } = new GridColumnMap<VlmDevice>()
        .Add("id", d => d.Id)
        .Add("code", d => d.Code)
        .Add("name", d => d.Name)
        .Add("vendor", d => d.Vendor)
        .Add("status", d => d.Status)
        .Add("is_active", d => d.IsActive)
        .Add("warehouse_id", d => d.WarehouseId)
        .Add("last_seen_at", d => d.LastSeenAt)
        .Add("created_at", d => d.CreatedAt);
}
