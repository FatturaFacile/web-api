// <copyright file="GetForecastAccuracyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Handles <see cref="GetForecastAccuracyQuery"/>.</summary>
/// <param name="forecasts">The forecasts.</param>
/// <param name="sales">The demand.</param>
/// <param name="labels">The product and warehouse names.</param>
/// <param name="clock">The clock.</param>
public sealed class GetForecastAccuracyQueryHandler(
    IRepository<SkuDemandForecast> forecasts,
    SalesDemandReader sales,
    ProductLabels labels,
    IDateTimeProvider clock) : IRequestHandler<GetForecastAccuracyQuery, AccuracyDto>
{
    /// <inheritdoc/>
    public Task<AccuracyDto> Handle(GetForecastAccuracyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static AccuracyMetrics Measure(IEnumerable<PeriodAccuracyDto> periods) =>
        AccuracyMetrics.From([.. periods.Select(p => (p.ActualQty, p.ForecastQty))]);

    private async Task<AccuracyDto> HandleCoreAsync(GetForecastAccuracyQuery query, CancellationToken cancellationToken)
    {
        var (productId, warehouseId) = (query.ProductId, query.WarehouseId);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var closed = (await forecasts.ListAsync(
                f => f.ForecastPeriodEnd < today && (productId == null || f.ProductId == productId),
                cancellationToken).ConfigureAwait(false))
            .Where(f => warehouseId is null || f.WarehouseId == warehouseId)
            .OrderBy(f => f.ForecastPeriodStart)
            .ThenBy(f => f.Id)
            .ToList();
        if (!string.IsNullOrWhiteSpace(query.Search) && closed.Count > 0)
        {
            var term = query.Search.Trim();
            var known = await labels.ProductsAsync(closed.Select(f => f.ProductId), cancellationToken).ConfigureAwait(false);
            closed = [.. closed.Where(f => known.TryGetValue(f.ProductId, out var p) && $"{p.Sku} {p.Name}".Contains(term, StringComparison.OrdinalIgnoreCase))];
        }

        if (closed.Count == 0)
        {
            return new AccuracyDto();
        }

        var demand = (await sales.ReadAsync(closed.Min(f => f.ForecastPeriodStart), closed.Max(f => f.ForecastPeriodEnd), productId, cancellationToken).ConfigureAwait(false))
            .ToLookup(l => (l.ProductId, l.WarehouseId));
        var periods = closed.ConvertAll(f => new PeriodAccuracyDto
        {
            ProductId = f.ProductId,
            WarehouseId = f.WarehouseId,
            PeriodStart = ForecastingDates.Iso(f.ForecastPeriodStart),
            PeriodEnd = ForecastingDates.Iso(f.ForecastPeriodEnd),
            ForecastQty = f.PredictedDemandQty,
            ActualQty = demand[(f.ProductId, f.WarehouseId)].Sum(l => l.Date >= f.ForecastPeriodStart && l.Date <= f.ForecastPeriodEnd ? l.Quantity : 0m),
        });
        var products = await labels.ProductsAsync(periods.Select(p => p.ProductId), cancellationToken).ConfigureAwait(false);
        var warehouses = await labels.WarehousesAsync(cancellationToken).ConfigureAwait(false);
        return new AccuracyDto
        {
            Global = Measure(periods),
            ByWarehouse = periods.GroupBy(p => p.WarehouseId).Select(g =>
            {
                var m = Measure(g);
                return new WarehouseAccuracyDto { WarehouseId = g.Key, WarehouseName = warehouses.GetValueOrDefault(g.Key), Mape = m.Mape, Wape = m.Wape, SampleSize = m.SampleSize };
            }).ToList(),
            BySku = periods.GroupBy(p => p.ProductId).Select(g =>
            {
                var m = Measure(g);
                var known = products.TryGetValue(g.Key, out var product);
                return new SkuAccuracyDto { ProductId = g.Key, Sku = known ? product.Sku : null, Name = known ? product.Name : null, Mape = m.Mape, Wape = m.Wape, SampleSize = m.SampleSize };
            }).ToList(),
            Periods = periods,
        };
    }
}
