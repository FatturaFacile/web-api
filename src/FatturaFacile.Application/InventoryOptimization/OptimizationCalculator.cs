// <copyright file="OptimizationCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The optimization calculator.</summary>
public static class OptimizationCalculator
{
    /// <summary>Runs the calculate operation.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <param name="classified">The classified.</param>
    /// <param name="seasonal">The seasonal.</param>
    /// <param name="inputs">The inputs.</param>
    /// <returns>The result.</returns>
    public static IReadOnlyList<SafetyStockCalculation> Calculate(
        OptimizationSnapshot snapshot,
        IReadOnlyList<(AbcXyzClassification Row, WindowAnalysis Window)> classified,
        IReadOnlyList<SeasonalIndex> seasonal,
        ReplenishmentInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(classified);
        ArgumentNullException.ThrowIfNull(seasonal);
        ArgumentNullException.ThrowIfNull(inputs);
        var months = seasonal.ToLookup(s => (s.StockItemId, s.WarehouseId), s => new SeasonalMonth(s.Month, s.SeasonalityIndex, s.HistoricalAvgDemand, s.DeSeasonalizedDemand));
        var incoming = inputs.Approved.ToLookup(s => (s.StockItemId, s.DestinationWarehouseId), s => s.SuggestedQty);
        var outgoing = inputs.Approved.ToLookup(s => (s.StockItemId, s.SourceWarehouseId), s => s.SuggestedQty);
        var rows = new List<SafetyStockCalculation>();
        foreach (var (pair, window) in classified.Where(c => c.Row.WarehouseId is not null))
        {
            var warehouseId = pair.WarehouseId!.Value;
            var key = (pair.StockItemId, warehouseId);
            var item = snapshot.Items[pair.StockItemId];
            var policy = snapshot.Policies[warehouseId];
            var level = snapshot.Stock.GetValueOrDefault(key) ?? new StockLevel(0, 0, Since: null);
            var (leadMean, leadDeviation, leadSource, leadSamples) = LeadTime(item, warehouseId, inputs, policy);
            var daily = pair.IsIntermittentCroston && pair.CrostonDemandRate is { } rate ? rate : window.Daily.Mean;
            var seasonalDaily = daily * SeasonalIndexCalculator.HorizonFactor([.. months[key]], snapshot.Today, leadMean);
            var safety = Math.Max(0, pair.ZScore) * SafetyStockFormulas.Uncertainty(leadMean, window.Daily.StdDev, seasonalDaily, leadDeviation);
            var holding = Math.Max(0, item.UnitCost) * Math.Max(0, (double)policy.HoldingCostRatePct) / 100;
            var annual = daily * 365;
            var minimum = inputs.Catalogue.TryGetValue(item.Sku, out var terms) ? terms.MinimumQuantity : 0;
            var economic = SafetyStockFormulas.EconomicOrderQuantity(annual, (double)policy.OrderingCost, holding, minimum, item.PackMultiple);
            var projected = Math.Max(0, level.OnHand - level.Reserved) + (double)incoming[key].Sum() - (double)outgoing[key].Sum();
            rows.Add(new SafetyStockCalculation
            {
                StockItemId = pair.StockItemId,
                ItemSku = item.Sku,
                ItemName = item.Name,
                WarehouseId = warehouseId,
                CalculationDate = snapshot.Today,
                CombinedQuadrant = pair.CombinedQuadrant,
                AvgDailyDemand = Math.Round(daily, 6, MidpointRounding.AwayFromZero),
                SeasonalDailyDemand = Math.Round(seasonalDaily, 6, MidpointRounding.AwayFromZero),
                DemandStdDev = Math.Round(window.Daily.StdDev, 6, MidpointRounding.AwayFromZero),
                AvgLeadTimeDays = Math.Round(leadMean, 4, MidpointRounding.AwayFromZero),
                LeadTimeStdDevDays = Math.Round(leadDeviation, 4, MidpointRounding.AwayFromZero),
                LeadTimeSource = leadSource,
                LeadTimeSampleSize = leadSamples,
                TargetServiceLevelPct = pair.TargetServiceLevelPct,
                ZScore = pair.ZScore,
                SafetyStockQty = Quantity(safety),
                ReorderPointQty = Quantity(SafetyStockFormulas.ReorderPoint(seasonalDaily, leadMean, safety)),
                EconomicOrderQuantity = Quantity(economic),
                AnnualDemand = Quantity(annual),
                OrderingCost = policy.OrderingCost,
                UnitHoldingCost = Quantity(holding),
                UnitCost = Quantity(item.UnitCost),
                CurrentStockQty = Quantity(level.OnHand),
                AvailableStockQty = Quantity(projected),
            });
        }

        return rows;
    }

    private static decimal Quantity(double value) => Math.Round((decimal)value, 4, MidpointRounding.AwayFromZero);

    private static (double Mean, double Deviation, string Source, int Samples) LeadTime(ItemFacts item, Guid warehouseId, ReplenishmentInputs inputs, OptimizationPolicy policy)
    {
        var days = inputs.LeadTimes[item.Id].Select(s => (double)s.Days).ToList();
        if (days.Count >= 2)
        {
            var mean = days.Average();
            var variance = days.Sum(d => (d - mean) * (d - mean)) / (days.Count - 1);
            return (mean, Math.Sqrt(variance), "history", days.Count);
        }

        if (inputs.RuleLeadTimes.TryGetValue((item.Id, warehouseId), out var configured))
        {
            return (configured, 0, "catalog", days.Count);
        }

        return inputs.Catalogue.TryGetValue(item.Sku, out var terms) && terms.LeadTimeDays is { } catalogue
            ? (catalogue, 0, "catalog", days.Count)
            : (policy.DefaultLeadTimeDays, 0, "policy", days.Count);
    }
}
