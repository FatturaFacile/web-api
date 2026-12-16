// <copyright file="PickingTaskGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>The columns of the pick tasks grid.</summary>
public static class PickingTaskGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<PickingTask> Map { get; } = new GridColumnMap<PickingTask>()
        .Add("id", t => t.Id)
        .Add("picking_wave_id", t => t.PickingWaveId)
        .Add("warehouse_id", t => t.WarehouseId)
        .Add("handoff_sequence", t => t.HandoffSequence)
        .Add("assigned_user_id", t => t.AssignedUserId)
        .Add("status", t => t.Status)
        .Add("total_lines", t => t.TotalLines)
        .Add("started_at", t => t.StartedAt)
        .Add("completed_at", t => t.CompletedAt);
}
