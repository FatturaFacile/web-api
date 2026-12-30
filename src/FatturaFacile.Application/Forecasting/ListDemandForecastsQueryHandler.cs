// <copyright file="ListDemandForecastsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Handles <see cref="ListDemandForecastsQuery"/>.</summary>
/// <param name="forecasts">The forecasts.</param>
/// <param name="labels">The product and warehouse names.</param>
/// <param name="sales">The demand.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="rules">The reorder rules.</param>
/// <param name="clock">The clock.</param>
public sealed class ListDemandForecastsQueryHandler(
    IRepository<SkuDemandForecast> forecasts,
    ProductLabels labels,
    SalesDemandReader sales,
    IRepository<StockMovement> movements,
    IRepository<StockItem> stockItems,
    IRepository<StockReorderRule> rules,
    IDateTimeProvider clock) : IRequestHandler<ListDemandForecastsQuery, IReadOnlyList<DemandRowDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DemandRowDto>> Handle(ListDemandForecastsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DemandRowDto>> HandleCoreAsync(ListDemandForecastsQuery query, CancellationToken cancellationToken)
    {
        var (productId, warehouseId) = (query.ProductId, query.WarehouseId);
        var all = await forecasts.ListAsync(
            f => (productId == null || f.ProductId == productId) && (warehouseId == null || f.WarehouseId == warehouseId),
            cancellationToken).ConfigureAwait(false);
        var latest = all
            .GroupBy(f => (f.ProductId, f.WarehouseId))
            .Select(g => g.OrderByDescending(f => f.ForecastPeriodStart).ThenByDescending(f => f.Id).First())
            .ToList();
        var products = await labels.ProductsAsync(latest.Select(f => f.ProductId), cancellationToken).ConfigureAwait(false);
        var term = query.Search?.Trim();
        _ = latest.RemoveAll(f => !products.TryGetValue(f.ProductId, out var p)
            || (!string.IsNullOrEmpty(term) && !$"{p.Sku} {p.Name}".Contains(term, StringComparison.OrdinalIgnoreCase)));
        if (latest.Count == 0)
        {
            return [];
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var end = new DateOnly(today.Year, today.Month, 1).AddDays(-1);
        var start = new DateOnly(end.Year, end.Month, 1).AddMonths(1 - ForecastingRules.ChartHistoryMonths);
        var history = (await sales.ReadAsync(start, end, productId, cancellationToken).ConfigureAwait(false))
            .GroupBy(l => (l.ProductId, l.WarehouseId, l.Date.Year, l.Date.Month))
            .ToDictionary(g => g.Key, g => g.Sum(l => l.Quantity));
        var productIds = latest.Select(f => f.ProductId).Distinct().ToArray();
        var stock = (await movements.ListAsync(m => m.ProductId != null && productIds.Contains(m.ProductId.Value), cancellationToken).ConfigureAwait(false))
            .Where(m => m.WarehouseId is not null)
            .GroupBy(m => (m.ProductId!.Value, m.WarehouseId!.Value))
            .ToDictionary(g => g.Key, g => g.Sum(m => m.SignedQuantity));
        var items = (await stockItems.ListAsync(i => i.ProductId != null && productIds.Contains(i.ProductId.Value), cancellationToken).ConfigureAwait(false))
            .GroupBy(i => i.ProductId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderBy(i => i.Id).First().Id);
        var itemIds = items.Values.ToArray();
        var ruled = (await rules.ListAsync(r => itemIds.Contains(r.StockItemId), cancellationToken).ConfigureAwait(false))
            .ToLookup(r => (r.StockItemId, r.WarehouseId));
        var warehouses = await labels.WarehousesAsync(cancellationToken).ConfigureAwait(false);
        var months = Enumerable.Range(0, ForecastingRules.ChartHistoryMonths).Select(start.AddMonths).ToList();

        return latest
            .Select(f =>
            {
                var rule = items.TryGetValue(f.ProductId, out var item) ? ruled[(item, f.WarehouseId)].FirstOrDefault() : null;
                return new DemandRowDto
                {
                    ForecastId = f.Id,
                    ProductId = f.ProductId,
                    Sku = products[f.ProductId].Sku,
                    ProductName = products[f.ProductId].Name,
                    WarehouseId = f.WarehouseId,
                    WarehouseName = warehouses.GetValueOrDefault(f.WarehouseId),
                    PeriodStart = ForecastingDates.Iso(f.ForecastPeriodStart),
                    PeriodEnd = ForecastingDates.Iso(f.ForecastPeriodEnd),
                    PredictedDemandQty = f.PredictedDemandQty,
                    ConfidenceLowerBound = f.ConfidenceLowerBound,
                    ConfidenceUpperBound = f.ConfidenceUpperBound,
                    CurrentStock = stock.GetValueOrDefault((f.ProductId, f.WarehouseId)),
                    CurrentReorderPoint = rule?.ReorderPoint,
                    CurrentSafetyStock = rule?.MinStockLevel,
                    RecommendedReorderPoint = f.RecommendedReorderPoint,
                    RecommendedSafetyStock = f.RecommendedSafetyStock,
                    SeasonalityIndex = f.SeasonalityIndex,
                    SupplierLeadTimeAvgDays = f.SupplierLeadTimeAvgDays,
                    SupplierLeadTimeStdDevDays = f.SupplierLeadTimeStdDevDays,
                    Model = f.Model,
                    AppliedToWmsAt = f.AppliedToWmsAt,
                    History = months.ConvertAll(m => new MonthlySalesDto(
                        m.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                        history.GetValueOrDefault((f.ProductId, f.WarehouseId, m.Year, m.Month)))),
                };
            })
            .OrderBy(r => r.Sku, StringComparer.Ordinal)
            .ThenBy(r => r.WarehouseName, StringComparer.Ordinal).ToList();
    }
}
