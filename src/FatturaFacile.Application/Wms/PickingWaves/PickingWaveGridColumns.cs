// <copyright file="PickingWaveGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>The columns of the picking waves grid.</summary>
public static class PickingWaveGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<PickingWave> Map { get; } = new GridColumnMap<PickingWave>()
        .Add("id", w => w.Id)
        .Add("warehouse_id", w => w.WarehouseId)
        .Add("wave_number", w => w.WaveNumber)
        .Add("strategy", w => w.Strategy)
        .Add("status", w => w.Status)
        .Add("total_orders", w => w.TotalOrders)
        .Add("total_lines", w => w.TotalLines)
        .Add("planned_start_at", w => w.PlannedStartAt)
        .Add("released_at", w => w.ReleasedAt)
        .Add("created_at", w => w.CreatedAt);
}
