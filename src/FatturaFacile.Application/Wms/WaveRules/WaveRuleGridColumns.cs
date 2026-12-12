// <copyright file="WaveRuleGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// The columns of the wave rules grid.
/// </summary>
public static class WaveRuleGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<WaveRule> Map { get; } = new GridColumnMap<WaveRule>()
        .Add("id", r => r.Id)
        .Add("warehouse_id", r => r.WarehouseId)
        .Add("name", r => r.Name)
        .Add("priority", r => r.Priority)
        .Add("min_tasks", r => r.MinTasks)
        .Add("max_tasks", r => r.MaxTasks)
        .Add("is_active", r => r.IsActive)
        .Add("created_at", r => r.CreatedAt);
}
