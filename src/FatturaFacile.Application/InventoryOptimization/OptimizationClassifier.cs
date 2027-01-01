// <copyright file="OptimizationClassifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The optimization classifier.</summary>
public static class OptimizationClassifier
{
    /// <summary>Runs the classify operation.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <returns>The result.</returns>
    public static IReadOnlyList<(AbcXyzClassification Row, WindowAnalysis Window)> Classify(OptimizationSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var rows = new List<(AbcXyzClassification Row, WindowAnalysis Window)>();

        // The whole company with the default policy, then each warehouse with its own.
        var demandByItem = snapshot.Demand.ToLookup(d => d.Key.Item, d => (IReadOnlyDictionary<DateOnly, DemandCell>)d.Value);
        var stockByItem = snapshot.Stock.ToLookup(s => s.Key.Item, s => s.Value);
        var companyWindows = snapshot.Items.Keys.ToDictionary(
            id => id,
            id => Window(snapshot, snapshot.Default, DemandWindow.Merge(demandByItem[id])));
        Add(rows, snapshot, snapshot.Default, warehouseId: null, companyWindows, id => stockByItem[id].Sum(l => Math.Max(0, l.OnHand)));

        foreach (var warehouse in snapshot.Warehouses)
        {
            var policy = snapshot.Policies[warehouse.Id];
            var local = snapshot.Items.Keys
                .Where(id => snapshot.Demand.ContainsKey((id, warehouse.Id)) || snapshot.Stock.ContainsKey((id, warehouse.Id)))
                .ToDictionary(id => id, id => Window(snapshot, policy, snapshot.Demand.GetValueOrDefault((id, warehouse.Id)) ?? []));
            Add(rows, snapshot, policy, warehouse.Id, local, id => Math.Max(0, snapshot.Stock.GetValueOrDefault((id, warehouse.Id))?.OnHand ?? 0));
        }

        return rows;
    }

    private static WindowAnalysis Window(OptimizationSnapshot snapshot, OptimizationPolicy policy, IReadOnlyDictionary<DateOnly, DemandCell> days)
    {
        var from = new DateOnly(snapshot.Today.Year, snapshot.Today.Month, 1).AddMonths(-policy.LookbackMonths);
        return DemandWindow.Analyze(days, from, snapshot.WindowEnd);
    }

    private static double Metric(WindowAnalysis window, ItemFacts item, string criterion) => criterion switch
    {
        OptimizationVocabulary.ContributionMargin => window.Quantity * (item.SalePrice - item.UnitCost),
        OptimizationVocabulary.PickFrequency => window.Picks,
        _ => window.Quantity * item.SalePrice,
    };

    private static void Add(
        List<(AbcXyzClassification Row, WindowAnalysis Window)> rows,
        OptimizationSnapshot snapshot,
        OptimizationPolicy policy,
        Guid? warehouseId,
        Dictionary<Guid, WindowAnalysis> windows,
        Func<Guid, double> onHand)
    {
        var metrics = windows.ToDictionary(w => w.Key, w => Metric(w.Value, snapshot.Items[w.Key], policy.AbcCriterion));
        var abc = AbcXyzClassifier.ClassifyAbc(metrics, policy.AbcAPct, policy.AbcBPct);
        var levels = OptimizationPolicyStore.Levels(policy);
        foreach (var (itemId, window) in windows)
        {
            var item = snapshot.Items[itemId];
            var monthly = window.Monthly;
            var xyz = AbcXyzClassifier.ClassifyXyz(monthly, policy.XyzXMaxCv, policy.XyzYMaxCv, policy.IntermittentZeroRatio);
            var intermittent = string.Equals(xyz, "Z", StringComparison.Ordinal)
                && AbcXyzClassifier.IsIntermittent(monthly, policy.IntermittentZeroRatio)
                && window.Days.Count >= 2;
            var rank = abc[itemId];
            var quadrant = rank.AbcClass + xyz;
            var level = levels[quadrant];
            var row = new AbcXyzClassification
            {
                StockItemId = itemId,
                ItemSku = item.Sku,
                ItemName = item.Name,
                WarehouseId = warehouseId,
                PeriodYear = snapshot.Today.Year,
                PeriodMonth = snapshot.Today.Month,
                AbcClass = rank.AbcClass,
                XyzClass = xyz,
                CombinedQuadrant = quadrant,
                MetricValue = Math.Round((decimal)rank.Metric, 4, MidpointRounding.AwayFromZero),
                CumulativeSharePct = rank.CumulativeSharePct,
                MeanDemand = Math.Round(monthly.Mean, 6, MidpointRounding.AwayFromZero),
                StdDevDemand = Math.Round(monthly.StdDev, 6, MidpointRounding.AwayFromZero),
                CoefficientOfVariation = Math.Round(monthly.CoefficientOfVariation, 6, MidpointRounding.AwayFromZero),
                IsIntermittentCroston = intermittent,
                CrostonDemandRate = intermittent ? Math.Round(CrostonForecaster.Rate(DemandWindow.DailySeries(window), Math.Clamp(policy.CrostonAlpha, 0.1, 0.3)), 6, MidpointRounding.AwayFromZero) : null,
                TargetServiceLevelPct = level,
                ZScore = Math.Round(InverseNormal.ZScoreForServiceLevel(level), 5, MidpointRounding.AwayFromZero),
                StockValue = Math.Round((decimal)(onHand(itemId) * item.UnitCost), 2, MidpointRounding.AwayFromZero),
            };
            rows.Add((row, window));
        }
    }
}
