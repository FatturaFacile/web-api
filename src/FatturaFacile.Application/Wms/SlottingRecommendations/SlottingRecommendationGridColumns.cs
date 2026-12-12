// <copyright file="SlottingRecommendationGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// The columns of the slotting recommendations grid.
/// </summary>
public static class SlottingRecommendationGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<SlottingRecommendation> Map { get; } = new GridColumnMap<SlottingRecommendation>()
        .Add("id", r => r.Id)
        .Add("warehouse_id", r => r.WarehouseId)
        .Add("stock_item_id", r => r.StockItemId)
        .Add("slotting_rule_id", r => r.SlottingRuleId)
        .Add("abc_class", r => r.AbcClass)
        .Add("velocity", r => r.Velocity)
        .Add("period_days", r => r.PeriodDays)
        .Add("from_bin_id", r => r.FromBinId)
        .Add("to_bin_id", r => r.ToBinId)
        .Add("target_bin_type", r => r.TargetBinType)
        .Add("status", r => r.Status)
        .Add("decided_at", r => r.DecidedAt)
        .Add("created_at", r => r.CreatedAt);
}
