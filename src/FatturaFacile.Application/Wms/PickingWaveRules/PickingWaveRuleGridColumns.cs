// <copyright file="PickingWaveRuleGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// The columns of the picking wave rules grid.
/// </summary>
public static class PickingWaveRuleGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<PickingWaveRule> Map { get; } = new GridColumnMap<PickingWaveRule>()
        .Add("id", r => r.Id)
        .Add("warehouse_id", r => r.WarehouseId)
        .Add("name", r => r.Name)
        .Add("code", r => r.Code)
        .Add("priority", r => r.Priority)
        .Add("delivery_priority", r => r.DeliveryPriority)
        .Add("default_picking_strategy", r => r.DefaultPickingStrategy)
        .Add("is_active", r => r.IsActive)
        .Add("created_at", r => r.CreatedAt);
}
