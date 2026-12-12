// <copyright file="InventoryKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Abc;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Computes the inventory KPIs (the legacy "InventoryKpiService"): the stock value at both ends of the period, the consumption,
/// the turnover and coverage, the dead stock and the count accuracy.
/// </summary>
/// <param name="reporter">The valuation reporter.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="items">The stock items.</param>
/// <param name="countLines">The count lines.</param>
/// <param name="countSessions">The count sessions.</param>
/// <param name="locator">The bin locator.</param>
public sealed class InventoryKpiCalculator(
    StockValuationReporter reporter,
    IRepository<StockMovement> movements,
    IRepository<StockItem> items,
    IRepository<InventoryCountLine> countLines,
    IRepository<InventoryCountSession> countSessions,
    BinLocator locator)
{
    /// <summary>
    /// Computes the KPIs.
    /// </summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="warehouseId">The warehouse to limit the KPIs to, or <see langword="null"/> for all.</param>
    /// <param name="deadStockDays">The days without consumption that make stock dead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The KPIs.</returns>
    public Task<InventoryKpisDto> CalculateAsync(DateOnly from, DateOnly to, Guid? warehouseId, int deadStockDays, CancellationToken cancellationToken) =>
        CalculateCoreAsync(from, to, warehouseId, deadStockDays, cancellationToken);

    private static DateTime StartOf(DateOnly day) => DateTime.SpecifyKind(day.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);

    private static DateTime EndOf(DateOnly day) => DateTime.SpecifyKind(day.ToDateTime(TimeOnly.MinValue).AddDays(1).AddTicks(-1), DateTimeKind.Utc);

    private static DateTime Moment(StockMovement movement) => movement.ExecutedAt ?? movement.CreatedAt ?? DateTime.MinValue;

    private async Task<InventoryKpisDto> CalculateCoreAsync(DateOnly from, DateOnly to, Guid? warehouseId, int deadStockDays, CancellationToken cancellationToken)
    {
        var start = StartOf(from);
        var end = EndOf(to);
        var startReport = await reporter.ReportAsync(start, warehouseId, forcedMethod: null, cancellationToken).ConfigureAwait(false);
        var endReport = await reporter.ReportAsync(end, warehouseId, forcedMethod: null, cancellationToken).ConfigureAwait(false);
        var average = InventoryMath.Amount((startReport.TotalValue + endReport.TotalValue) / 2m);

        var consumption = await ConsumptionAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        var consumed = InventoryMath.Amount(consumption.Where(m => Moment(m) >= start && Moment(m) <= end).Sum(m => m.TotalValuation));
        var days = Math.Max(1, to.DayNumber - from.DayNumber + 1);
        var daily = Math.Round(consumed / days, 4, MidpointRounding.AwayFromZero);

        return new InventoryKpisDto(
            from,
            to,
            warehouseId,
            days,
            startReport.TotalValue,
            endReport.TotalValue,
            average,
            consumed,
            average == 0m ? null : Math.Round(consumed / average, 4, MidpointRounding.AwayFromZero),
            daily > 0m ? Math.Round(endReport.TotalValue / daily, 2, MidpointRounding.AwayFromZero) : null,
            await DeadStockAsync(end, deadStockDays, endReport, consumption, cancellationToken).ConfigureAwait(false),
            await AccuracyAsync(start, end, warehouseId, cancellationToken).ConfigureAwait(false));
    }

    private async Task<IReadOnlyList<StockMovement>> ConsumptionAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var types = AbcClassificationService.NonConsumptionTypes.ToArray();
        var outbound = (await movements.ListAsync(m => m.StockItemId != null && m.SourceLocationId != null && m.DestinationLocationId == null, cancellationToken).ConfigureAwait(false))
            .Where(m => m.MovementType is null || !types.Contains(m.MovementType))
            .ToList();
        if (warehouseId is null)
        {
            return outbound;
        }

        var located = await locator.LocateAsync([.. outbound.Select(m => m.SourceLocationId!.Value).Distinct()], cancellationToken).ConfigureAwait(false);
        return [.. outbound.Where(m => located.TryGetValue(m.SourceLocationId!.Value, out var place) && place.WarehouseId == warehouseId)];
    }

    private async Task<InventoryDeadStockDto> DeadStockAsync(DateTime end, int days, ValuationReportDto endReport, IReadOnlyList<StockMovement> consumption, CancellationToken cancellationToken)
    {
        var since = end.AddDays(-days);
        var onHand = endReport.Items.GroupBy(r => r.StockItemId).Where(g => g.Sum(r => r.Quantity) > 0m).ToDictionary(g => g.Key);
        var active = consumption.Where(m => Moment(m) >= since).Select(m => m.StockItemId!.Value).ToHashSet();
        var lastConsumed = consumption.GroupBy(m => m.StockItemId!.Value).ToDictionary(g => g.Key, g => g.Max(Moment));
        var ids = onHand.Keys.Where(id => !active.Contains(id)).ToList();
        var dead = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Sku, StringComparer.Ordinal).ToList();
        var rows = dead.ConvertAll(
            i => new InventoryDeadStockItemDto(
                i.Id,
                i.Sku,
                i.Name,
                InventoryMath.Quantity(onHand[i.Id].Sum(r => r.Quantity)),
                InventoryMath.Amount(onHand[i.Id].Sum(r => r.Value)),
                lastConsumed.TryGetValue(i.Id, out var last) ? last : null));
        return new InventoryDeadStockDto(days, rows.Count, InventoryMath.Amount(rows.Sum(r => r.Value)), rows);
    }

    private async Task<InventoryCountAccuracyDto> AccuracyAsync(DateTime start, DateTime end, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var lines = await countLines.ListAsync(l => l.CountedQuantity != null && l.CountedAt >= start && l.CountedAt <= end, cancellationToken).ConfigureAwait(false);
        if (warehouseId is { } warehouse)
        {
            var sessionIds = lines.Select(l => l.InventoryCountSessionId).Distinct().ToList();
            var inWarehouse = (await countSessions.ListAsync(s => sessionIds.Contains(s.Id) && s.WarehouseId == warehouse, cancellationToken).ConfigureAwait(false)).Select(s => s.Id).ToHashSet();
            lines = [.. lines.Where(l => inWarehouse.Contains(l.InventoryCountSessionId))];
        }

        var exact = lines.Count(l => l.DiscrepancyQuantity == 0m);
        return new InventoryCountAccuracyDto(
            lines.Count,
            exact,
            lines.Count == 0 ? null : Math.Round(exact * 100m / lines.Count, 2, MidpointRounding.AwayFromZero),
            InventoryMath.Amount(lines.Sum(l => Math.Abs(l.DiscrepancyValuation))));
    }
}
