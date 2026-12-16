// <copyright file="ActivityCostMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Allocation;
using FatturaFacile.Domain.IndustrialCosting;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>The arithmetic of the activity based costing (Laravel "ActivityCostMath").</summary>
public static class ActivityCostMath
{
    /// <summary>Gets the cost per driver unit.</summary>
    /// <param name="totalCost">The activity cost.</param>
    /// <param name="totalVolume">The driver volume.</param>
    /// <returns>The rate, zero without volume.</returns>
    public static decimal PoolRate(decimal totalCost, decimal totalVolume) => totalVolume > 0m ? CostRounding.Rate(totalCost / totalVolume) : 0m;

    /// <summary>Costs a batch from its driver consumption; unknown pools and empty volumes are skipped.</summary>
    /// <param name="standard">The accounting standard.</param>
    /// <param name="item">The batch.</param>
    /// <param name="pools">The pools by code.</param>
    /// <param name="traditionalPerUnit">The volume based overhead per unit.</param>
    /// <returns>The figures.</returns>
    public static AbcBatchCost Cost(string standard, AbcItemInput item, IReadOnlyDictionary<string, AbcActivityPool> pools, decimal traditionalPerUnit)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(pools);
        var activities = new List<AbcActivityCostDto>();
        foreach (var used in item.Consumption.GroupBy(c => c.PoolCode.Value!, c => c.DriverVolume.Value ?? 0m, StringComparer.Ordinal))
        {
            var volume = used.Sum();
            if (volume > 0m && pools.TryGetValue(used.Key, out var pool))
            {
                var rate = PoolRate(pool.TotalActivityCost, pool.TotalDriverVolume);
                activities.Add(new AbcActivityCostDto(used.Key, pool.Name, CostRounding.Rate(volume), rate, CostRounding.Amount(volume * rate)));
            }
        }

        var overhead = activities.Sum(a => a.Cost);
        var material = item.DirectMaterial.Value ?? 0m;
        var labor = item.DirectLabor.Value ?? 0m;
        var machine = item.DirectMachine.Value ?? 0m;
        var direct = material + labor + machine;
        var admin = CostRounding.Amount((direct + overhead) * AbcSettings.AdminOverheadRatePct / 100m);
        var structure = InventoryMethodology.Structure(standard, direct, overhead, item.SubActivityCost.Value ?? 0m, admin);
        var quantity = item.Quantity.Value ?? 0m;
        var revenue = CostRounding.Amount(quantity * (item.SellingPrice.Value ?? 0m));
        var margin1 = CostRounding.Amount(revenue - material - labor);
        var margin2 = CostRounding.Amount(margin1 - machine);
        var margin3 = CostRounding.Amount(margin2 - overhead);
        var traditional = CostRounding.Amount(traditionalPerUnit * quantity);
        return new AbcBatchCost(
            activities,
            overhead,
            traditional,
            structure,
            revenue,
            margin1,
            margin2,
            margin3,
            Percent(margin3, revenue),
            Percent(revenue - direct - traditional, revenue));
    }

    private static decimal Percent(decimal value, decimal revenue) => revenue > 0m ? CostRounding.Amount(value / revenue * 100m) : 0m;
}
