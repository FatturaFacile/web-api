// <copyright file="OptimizationSeasonality.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The optimization seasonality.</summary>
public static class OptimizationSeasonality
{
    /// <summary>Runs the build operation.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <returns>The result.</returns>
    public static IReadOnlyList<SeasonalIndex> Build(OptimizationSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var rows = new List<SeasonalIndex>();
        var categoryDays = snapshot.Demand
            .Where(d => snapshot.Items.ContainsKey(d.Key.Item))
            .ToLookup(d => (snapshot.Items[d.Key.Item].CategoryId, d.Key.Warehouse), d => (IReadOnlyDictionary<DateOnly, DemandCell>)d.Value);
        var categoryProfiles = new Dictionary<(Guid Category, Guid Warehouse), SeasonalProfile>();
        foreach (var key in snapshot.Demand.Keys.Union(snapshot.Stock.Keys))
        {
            if (!snapshot.Items.TryGetValue(key.Item, out var item) || !snapshot.Policies.ContainsKey(key.Warehouse))
            {
                continue;
            }

            var own = DemandWindow.Seasonality(snapshot.Demand.GetValueOrDefault(key) ?? [], snapshot.HistoryStart, snapshot.WindowEnd);
            var categoryKey = (item.CategoryId, key.Warehouse);
            if (!categoryProfiles.TryGetValue(categoryKey, out var category))
            {
                category = DemandWindow.Seasonality(DemandWindow.Merge(categoryDays[categoryKey]), snapshot.HistoryStart, snapshot.WindowEnd);
                categoryProfiles[categoryKey] = category;
            }

            var fallback = own.IsDefault && !category.IsDefault;
            foreach (var month in own.Months)
            {
                // A fallback takes the shape of the category and keeps the average demand of the item.
                var index = fallback ? category.Months[month.Month - 1].Index : month.Index;
                rows.Add(new SeasonalIndex
                {
                    StockItemId = key.Item,
                    CategoryId = fallback ? item.CategoryId : null,
                    WarehouseId = key.Warehouse,
                    Month = month.Month,
                    SeasonalityIndex = index,
                    HistoricalAvgDemand = Math.Round(month.HistoricalAverage, 6, MidpointRounding.AwayFromZero),
                    DeSeasonalizedDemand = index > 0 ? Math.Round(month.HistoricalAverage / index, 6, MidpointRounding.AwayFromZero) : 0,
                    IsDefault = own.IsDefault && !fallback,
                });
            }
        }

        return rows;
    }
}
