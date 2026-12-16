// <copyright file="VlmRequestGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// The columns of the lift request grid.
/// </summary>
public static class VlmRequestGridColumns
{
    /// <summary>Gets the sortable and filterable columns.</summary>
    public static GridColumnMap<VlmRequest> Map { get; } = new GridColumnMap<VlmRequest>()
        .Add("id", r => r.Id)
        .Add("vlm_device_id", r => r.VlmDeviceId)
        .Add("request_type", r => r.RequestType)
        .Add("status", r => r.Status)
        .Add("tray_code", r => r.TrayCode)
        .Add("picking_task_id", r => r.PickingTaskId)
        .Add("created_at", r => r.CreatedAt);
}
