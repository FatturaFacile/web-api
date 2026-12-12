// <copyright file="WaveGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// The columns of the waves grid.
/// </summary>
public static class WaveGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<WmsWave> Map { get; } = new GridColumnMap<WmsWave>()
        .Add("id", w => w.Id)
        .Add("warehouse_id", w => w.WarehouseId)
        .Add("wave_rule_id", w => w.WaveRuleId)
        .Add("number", w => w.Number)
        .Add("status", w => w.Status)
        .Add("task_count", w => w.TaskCount)
        .Add("released_at", w => w.ReleasedAt)
        .Add("completed_at", w => w.CompletedAt)
        .Add("created_at", w => w.CreatedAt);
}
