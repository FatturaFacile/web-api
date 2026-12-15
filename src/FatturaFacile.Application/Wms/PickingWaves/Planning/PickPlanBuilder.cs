// <copyright file="PickPlanBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.PickingWaves.Routing;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaves.Planning;

/// <summary>
/// Turns what the orders take from the shelves into routed tasks (Laravel "PickPlanBuilder"): wave and cluster make one stop per order
/// line and bin, batch merges identical item, lot and bin with shares, zone splits the stops into one task per zone.
/// </summary>
public static class PickPlanBuilder
{
    /// <summary>Builds the plan.</summary>
    /// <param name="strategy">The picking strategy.</param>
    /// <param name="orders">The orders in sequence.</param>
    /// <param name="bins">The positions of the bins.</param>
    /// <param name="slotByOrder">The cart compartment of every order of a cluster wave.</param>
    /// <returns>The plan.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">A bin has no position.</exception>
    public static PickPlan Build(string strategy, IReadOnlyList<PickPlanOrder> orders, IReadOnlyDictionary<Guid, PickBin> bins, IReadOnlyDictionary<Guid, Guid> slotByOrder)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentNullException.ThrowIfNull(bins);
        ArgumentNullException.ThrowIfNull(slotByOrder);
        var raw = orders.SelectMany(o => o.Supply.Select(r => (OrderId: o.SalesOrderId, Row: r))).ToList();
        if (raw.Count == 0)
        {
            return new PickPlan([], 0, 0, 0);
        }

        if (raw.Exists(r => !bins.ContainsKey(r.Row.BinId)))
        {
            throw WmsErrors.PickingWaveBinUnknown();
        }

        var floor = Floor(raw.Select(r => r.Row.BinId).Distinct().Select(id => bins[id]).ToList());
        var lines = string.Equals(strategy, WmsPickingStrategies.Batch, StringComparison.Ordinal) ? Merge(raw, slotByOrder) : PerOrder(raw, slotByOrder);
        var byZone = string.Equals(strategy, WmsPickingStrategies.Zone, StringComparison.Ordinal);
        var groups = lines
            .GroupBy(l => byZone ? bins[l.BinId].ZoneId : Guid.Empty)
            .OrderBy(g => bins[g.First().BinId].ZoneCode, NaturalTextComparer.Instance)
            .ToList();
        var tasks = new List<PickPlanTask>(groups.Count);
        var total = 0.0;
        foreach (var group in groups)
        {
            var members = group.ToList();
            var route = SerpentineRouter.Route([.. members.Select((l, index) => floor[l.BinId] with { Key = index })]);
            foreach (var step in route.Steps)
            {
                members[step.Key].RouteSequence = step.Sequence;
                members[step.Key].StepDistanceMeters = Meters(step.DistanceMeters);
            }

            total += route.TotalMeters;
            tasks.Add(new PickPlanTask(byZone ? group.Key : null, tasks.Count + 1, Meters(route.TotalMeters), [.. members.OrderBy(l => l.RouteSequence)]));
        }

        var backY = floor.Values.Max(p => p.Y);
        var baseline = raw.GroupBy(r => r.OrderId).Sum(trip => SerpentineRouter.TourLength([.. trip.Select(r => floor[r.Row.BinId])], backY));
        var saved = baseline > 0 ? Math.Max(0, (baseline - total) / baseline * 100) : 0;
        return new PickPlan(tasks, Meters(total), Meters(baseline), Meters(saved));
    }

    /// <summary>Places the bins of a wave on the floor every route of the wave is computed on.</summary>
    /// <param name="bins">The bins.</param>
    /// <returns>The position by bin.</returns>
    public static IReadOnlyDictionary<Guid, RoutePoint> Floor(IReadOnlyList<PickBin> bins)
    {
        ArgumentNullException.ThrowIfNull(bins);
        var points = SerpentineRouter.Place([.. bins.Select((b, index) => new RouteStop(index, b.ZoneCode, b.Aisle, b.WalkSequence, b.X, b.Y, b.Z, b.Code))]);
        return bins.Select((b, index) => (b.Id, Point: points[index])).ToDictionary(p => p.Id, p => p.Point);
    }

    private static decimal Meters(double value) => Math.Round((decimal)value, 2, MidpointRounding.AwayFromZero);

    private static List<PickPlanLine> PerOrder(List<(Guid OrderId, PickSupplyRow Row)> raw, IReadOnlyDictionary<Guid, Guid> slotByOrder) =>
        raw.ConvertAll(r => new PickPlanLine
        {
            SalesOrderId = r.OrderId,
            SalesOrderItemId = r.Row.SalesOrderItemId,
            ProductId = r.Row.ProductId,
            StockItemId = r.Row.StockItemId,
            BinId = r.Row.BinId,
            LotId = r.Row.LotId,
            Quantity = r.Row.Quantity,
            SlotId = slotByOrder.TryGetValue(r.OrderId, out var slot) ? slot : null,
        });

    private static List<PickPlanLine> Merge(List<(Guid OrderId, PickSupplyRow Row)> raw, IReadOnlyDictionary<Guid, Guid> slotByOrder)
    {
        var merged = new Dictionary<(Guid Item, Guid Bin, Guid? Lot), PickPlanLine>();
        foreach (var (orderId, row) in raw)
        {
            var key = (row.StockItemId, row.BinId, row.LotId);
            if (!merged.TryGetValue(key, out var line))
            {
                line = new PickPlanLine { ProductId = row.ProductId, StockItemId = row.StockItemId, BinId = row.BinId, LotId = row.LotId };
                merged[key] = line;
            }

            line.Quantity += row.Quantity;
            line.Shares.Add(new PickPlanShare(orderId, row.SalesOrderItemId, row.Quantity, slotByOrder.TryGetValue(orderId, out var slot) ? slot : null));
        }

        return [.. merged.Values];
    }
}
