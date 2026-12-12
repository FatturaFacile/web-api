// <copyright file="SlottingRuleGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// The columns of the slotting rules grid.
/// </summary>
public static class SlottingRuleGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<SlottingRule> Map { get; } = new GridColumnMap<SlottingRule>()
        .Add("id", r => r.Id)
        .Add("warehouse_id", r => r.WarehouseId)
        .Add("name", r => r.Name)
        .Add("abc_class", r => r.AbcClass)
        .Add("target_bin_type", r => r.TargetBinType)
        .Add("priority", r => r.Priority)
        .Add("is_active", r => r.IsActive)
        .Add("created_at", r => r.CreatedAt);
}
