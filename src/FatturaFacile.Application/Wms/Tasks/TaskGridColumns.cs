// <copyright file="TaskGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// The grid columns of the tasks.
/// </summary>
public static class TaskGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<WmsTask> Map { get; } = new GridColumnMap<WmsTask>()
        .Add("id", t => t.Id)
        .Add("warehouse_id", t => t.WarehouseId)
        .Add("task_type", t => t.TaskType)
        .Add("status", t => t.Status)
        .Add("priority", t => t.Priority)
        .Add("stock_item_id", t => t.StockItemId)
        .Add("assigned_to", t => t.AssignedTo)
        .Add("wave_id", t => t.WaveId)
        .Add("reference", t => t.Reference)
        .Add("planned_quantity", t => t.PlannedQuantity)
        .Add("due_at", t => t.DueAt)
        .Add("completed_at", t => t.CompletedAt)
        .Add("created_at", t => t.CreatedAt);
}
