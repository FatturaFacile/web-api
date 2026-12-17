// <copyright file="CostingReportBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>Builds the variance analysis and the statutory WIP valuation (OIC 13 / art. 92 TUIR, art. 960c CO / Swiss GAAP FER 17). A positive
/// variance is unfavorable.</summary>
/// <param name="variances">The variances.</param>
/// <param name="ledgers">The ledgers.</param>
/// <param name="source">The production orders.</param>
public sealed class CostingReportBuilder(IRepository<ProductionCostVarianceBreakdown> variances, IRepository<ProductionOrderCostLedger> ledgers, IProductionOrderSource source)
{
    private const int MaxOrders = 2000;

    private static readonly Dictionary<string, string> LegalBases = new(StringComparer.Ordinal)
    {
        ["italian_oic13_tuir"] = "OIC 13 / art. 92 TUIR",
        ["swiss_co_fer17"] = "Art. 960c CO / Swiss GAAP FER 17",
    };

    /// <summary>Builds the analysis.</summary>
    /// <param name="filter">The validated filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<VarianceReport> BuildAsync(CostingReportFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return BuildCoreAsync(filter, cancellationToken);
    }

    /// <summary>Builds the statutory valuation of the open orders.</summary>
    /// <param name="filter">The validated filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The schedule.</returns>
    public Task<WipSchedule> WipAsync(CostingReportFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return WipCoreAsync(filter, cancellationToken);
    }

    private static decimal Round(decimal value) => LedgerContract.Amount(value);

    private static DateOnly? Day(string? value) =>
        string.IsNullOrEmpty(value) ? null : DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static Guid? Id(string? value) => string.IsNullOrEmpty(value) ? null : Guid.Parse(value);

    private static bool InPeriod(ProductionCostVarianceBreakdown row, DateOnly? from, DateOnly? to) =>
        (from is null || row.SettledOn >= from) && (to is null || row.SettledOn <= to);

    private static bool InCategory(VarianceColumn column, string? category)
    {
        if (string.IsNullOrEmpty(category))
        {
            return true;
        }

        var scrap = string.Equals(category, "material", StringComparison.Ordinal) && column.Name.StartsWith("scrap_", StringComparison.Ordinal);
        return scrap || column.Name.StartsWith(category, StringComparison.Ordinal);
    }

    /// <summary>Entries by absolute variance, with the cumulative percentage of the absolute total.</summary>
    /// <param name="entries">The entries.</param>
    /// <returns>The ranking.</returns>
    private static List<ParetoEntry> Rank(IEnumerable<(string Key, string Label, decimal Value)> entries)
    {
        var ordered = entries.Where(e => e.Value != 0m).OrderByDescending(e => Math.Abs(e.Value)).ToList();
        var total = ordered.Sum(e => Math.Abs(e.Value));
        var running = 0m;
        return ordered.ConvertAll(e =>
        {
            running += Math.Abs(e.Value);
            return new ParetoEntry(e.Key, e.Label, Round(e.Value), Math.Round(running / total * 100m, 2, MidpointRounding.AwayFromZero));
        });
    }

    private static List<ParetoEntry> RankBy(IEnumerable<ProductionCostVarianceBreakdown> rows, Func<ProductionCostVarianceBreakdown, string> key, IReadOnlyDictionary<string, string> labels, IReadOnlyList<VarianceColumn> columns) =>
        Rank(rows.GroupBy(key, StringComparer.Ordinal).Select(group => (
            group.Key,
            labels.GetValueOrDefault(group.Key, group.Key),
            group.Sum(row => columns.Sum(column => column.Get(VarianceColumns.ToLine(row)))))));

    private static VarianceOrderRow OrderRow(ProductionCostVarianceBreakdown row) => new()
    {
        ProductionOrderId = row.ProductionOrderId,
        OrderNumber = row.Label,
        MfgItemId = row.MfgItemId,
        DepartmentCode = row.DepartmentCode,
        SettledOn = row.SettledOn,
        StandardCostForOutput = row.StandardCostForOutput,
        ActualCost = row.ActualCost,
        MaterialUsageVariance = row.MaterialUsageVariance,
        MaterialPriceVariance = row.MaterialPriceVariance,
        ScrapYieldVariance = row.ScrapYieldVariance,
        LaborEfficiencyVariance = row.LaborEfficiencyVariance,
        LaborRateVariance = row.LaborRateVariance,
        MachineEfficiencyVariance = row.MachineEfficiencyVariance,
        MachineRateVariance = row.MachineRateVariance,
        SubcontractingVariance = row.SubcontractingVariance,
        OverheadAbsorptionVariance = row.OverheadAbsorptionVariance,
        TotalVariance = row.TotalVariance,
    };

    private async Task<List<ProductionCostVarianceBreakdown>> OrderRowsAsync(CostingReportFilter filter, CancellationToken cancellationToken)
    {
        var from = Day(filter.From);
        var to = Day(filter.To);
        var itemId = Id(filter.ItemId);
        var rows = await variances.ListAsync(v => v.Scope == LedgerContract.OrderScope, cancellationToken).ConfigureAwait(false);
        var selected = rows.Where(v => InPeriod(v, from, to) && (itemId is null || v.MfgItemId == itemId));
        var department = filter.DepartmentCode;
        if (!string.IsNullOrEmpty(department))
        {
            var lines = await variances.ListAsync(v => v.Scope == LedgerContract.LineScope && v.DepartmentCode == department, cancellationToken).ConfigureAwait(false);
            var matching = lines.Select(l => l.ProductionOrderId).ToHashSet();
            selected = selected.Where(r => matching.Contains(r.ProductionOrderId));
        }

        if (Id(filter.WorkCenterId) is { } centerId)
        {
            var lines = await variances.ListAsync(v => v.Scope == LedgerContract.LineScope && v.WorkCenterId == centerId, cancellationToken).ConfigureAwait(false);
            var matching = lines.Select(l => l.ProductionOrderId).ToHashSet();
            selected = selected.Where(r => matching.Contains(r.ProductionOrderId));
        }

        return [.. selected.OrderByDescending(r => r.SettledOn).ThenByDescending(r => r.CreatedAt).Take(MaxOrders)];
    }

    private async Task<VarianceReport> BuildCoreAsync(CostingReportFilter filter, CancellationToken cancellationToken)
    {
        var orders = await OrderRowsAsync(filter, cancellationToken).ConfigureAwait(false);
        var orderIds = orders.ConvertAll(o => o.ProductionOrderId);
        var centerFilter = Id(filter.WorkCenterId);
        var lines = await variances.ListAsync(
            v => v.Scope == LedgerContract.LineScope && orderIds.Contains(v.ProductionOrderId) && (centerFilter == null || v.WorkCenterId == centerFilter),
            cancellationToken).ConfigureAwait(false);
        var columns = VarianceColumns.All.Where(c => InCategory(c, filter.Category)).ToList();
        var totals = VarianceCalculator.Total(orders.Select(VarianceColumns.ToLine));

        var centers = await source.ListWorkCentersAsync([.. lines.Where(l => l.WorkCenterId != null).Select(l => l.WorkCenterId!.Value).Distinct()], cancellationToken).ConfigureAwait(false);
        var centerLabels = centers.ToDictionary(c => c.Id.ToString(), c => $"{c.Code} · {c.Name}", StringComparer.Ordinal);
        var books = await ledgers.ListAsync(l => orderIds.Contains(l.ProductionOrderId), cancellationToken).ConfigureAwait(false);
        var itemLabels = books.DistinctBy(l => l.ItemId).ToDictionary(l => l.ItemId.ToString(), l => $"{l.ItemCode} · {l.ItemName}", StringComparer.Ordinal);

        var paretos = new VarianceParetos(
            Rank(columns.Select(c => (c.Name, c.Name, c.Get(totals)))),
            RankBy(lines.Where(l => l.WorkCenterId != null), l => l.WorkCenterId!.Value.ToString(), centerLabels, columns),
            RankBy(lines.Where(l => l.DepartmentCode != null), l => l.DepartmentCode!, new Dictionary<string, string>(StringComparer.Ordinal), columns),
            RankBy(orders.Where(o => o.MfgItemId != null), o => o.MfgItemId!.Value.ToString(), itemLabels, columns));

        List<WaterfallStep> waterfall = [new("standard_cost", "total", Round(totals.StandardCost))];
        waterfall.AddRange(columns.Select(c => new WaterfallStep(c.Name, "delta", Round(c.Get(totals)))));
        waterfall.Add(new("actual_cost", "total", Round(totals.StandardCost + columns.Sum(c => c.Get(totals)))));

        var open = await ledgers.ListAsync(l => l.Status == LedgerContract.Open || l.Status == LedgerContract.WipActive, cancellationToken).ConfigureAwait(false);
        var total = orders.Sum(o => o.TotalVariance);
        var unfavorable = orders.Where(o => o.TotalVariance > 0m).Sum(o => o.TotalVariance);
        var material = totals.MaterialUsageVariance + totals.MaterialPriceVariance + totals.ScrapYieldVariance;
        var kpis = new CostingKpis(
            orders.Count,
            Round(totals.StandardCost),
            Round(totals.ActualCost),
            Round(total),
            Round(unfavorable),
            Round(total - unfavorable),
            Round(material),
            Round(total - material),
            Round(open.Sum(l => l.CurrentWipBalance)));

        var schedule = await WipCoreAsync(filter, cancellationToken).ConfigureAwait(false);
        return new(filter with { Standard = schedule.Standard }, kpis, paretos, waterfall, [.. orders.Select(OrderRow)], schedule);
    }

    private async Task<WipSchedule> WipCoreAsync(CostingReportFilter filter, CancellationToken cancellationToken)
    {
        var standard = string.IsNullOrEmpty(filter.Standard) ? "italian_oic13_tuir" : filter.Standard;
        var day = string.IsNullOrEmpty(filter.FiscalYear)
            ? Day(filter.To)
            : new DateOnly(int.Parse(filter.FiscalYear, CultureInfo.InvariantCulture), 12, 31);
        var cutoff = day?.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc);
        var open = await ledgers.ListAsync(
            l => (l.Status == LedgerContract.Open || l.Status == LedgerContract.WipActive) && (cutoff == null || l.CreatedAt <= cutoff),
            cancellationToken).ConfigureAwait(false);
        var found = await source.ListOrdersAsync([.. open.Select(l => l.ProductionOrderId)], cancellationToken).ConfigureAwait(false);
        var orders = found.ToDictionary(o => o.Id);
        var centers = await source.ListWorkCentersAsync([.. found.SelectMany(o => o.Operations).Select(o => o.WorkCenterId).Distinct()], cancellationToken).ConfigureAwait(false);
        var departments = centers.Where(c => c.DepartmentCode != null).ToDictionary(c => c.Id, c => c.DepartmentCode);
        var itemId = Id(filter.ItemId);

        var rows = new List<WipRow>();
        foreach (var ledger in open.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id))
        {
            if (!orders.TryGetValue(ledger.ProductionOrderId, out var order) || (itemId is not null && order.ItemId != itemId))
            {
                continue;
            }

            var department = order.Operations
                .Select(o => departments.GetValueOrDefault(o.WorkCenterId))
                .Where(code => code is not null)
                .Order(StringComparer.Ordinal)
                .FirstOrDefault();
            if (!string.IsNullOrEmpty(filter.DepartmentCode) && !string.Equals(department, filter.DepartmentCode, StringComparison.Ordinal))
            {
                continue;
            }

            rows.Add(new(order.Id, order.Number, order.ItemCode, order.ItemName, department, order.Status, WipValuer.Value(ledger)));
        }

        var totals = new WipAmounts(
            rows.Sum(r => r.Amounts.DirectProductionCost),
            rows.Sum(r => r.Amounts.AbsorbedIndustrialOverhead),
            rows.Sum(r => r.Amounts.ExcludedNonProductionCost),
            rows.Sum(r => r.Amounts.ProductionCost),
            rows.Sum(r => r.Amounts.WriteDown),
            rows.Sum(r => r.Amounts.Valuation),
            rows.Sum(r => r.Amounts.WipBalance));
        return new(standard, LegalBases[standard], rows, totals);
    }
}
