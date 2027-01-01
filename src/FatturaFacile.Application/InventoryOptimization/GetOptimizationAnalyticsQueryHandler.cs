// <copyright file="GetOptimizationAnalyticsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get optimization analytics query handler.</summary>
/// <param name="data">The data.</param>
/// <param name="classifications">The classifications.</param>
/// <param name="latest">The latest.</param>
/// <param name="currency">The currency.</param>
/// <param name="clock">The clock.</param>
public sealed class GetOptimizationAnalyticsQueryHandler(
    OptimizationData data,
    ClassificationReader classifications,
    LatestCalculations latest,
    CurrencyReader currency,
    IDateTimeProvider clock) : IRequestHandler<GetOptimizationAnalyticsQuery, AnalyticsDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<AnalyticsDto> Handle(GetOptimizationAnalyticsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AnalyticsDto> HandleCoreAsync(GetOptimizationAnalyticsQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var eligible = (await data.WarehousesAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false)).Select(w => w.Id).ToHashSet();
        var items = await data.ItemsAsync(cancellationToken).ConfigureAwait(false);
        var stock = await data.StockAsync(cancellationToken).ConfigureAwait(false);
        var outbound = await data.OutboundAsync(DateOnly.MinValue.AddDays(1), today, cancellationToken).ConfigureAwait(false);
        var classZ = (await classifications.LatestAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.StockItemId, c => string.Equals(c.XyzClass, "Z", StringComparison.Ordinal));
        var capital = 0m;
        var ageing = new List<(decimal Value, int IdleDays, bool IsClassZ)>();
        foreach (var (key, level) in stock.Where(s => s.Value.OnHand > 0 && eligible.Contains(s.Key.Warehouse) && items.ContainsKey(s.Key.Item)))
        {
            var value = (decimal)(level.OnHand * items[key.Item].UnitCost);
            capital += value;

            // Idle since the last issue of the warehouse, or since the oldest stock arrived when nothing ever left.
            var oldest = level.Since is { } since ? DateOnly.FromDateTime(since) : today;
            var reference = outbound.TryGetValue(key, out var days) && days.Count > 0 ? days.Keys.Max() : oldest;
            ageing.Add((value, Math.Max(0, today.DayNumber - reference.DayNumber), classZ.GetValueOrDefault(key.Item, defaultValue: true)));
        }

        var yearAgo = today.AddYears(-1);
        var cogs = (decimal)outbound.Where(o => eligible.Contains(o.Key.Warehouse)).SelectMany(o => o.Value).Where(d => d.Key >= yearAgo).Sum(d => d.Value.Value);
        var safety = (await latest.LoadAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false)).Sum(c => c.SafetyStockQty * c.UnitCost);
        var turnover = capital > 0m ? cogs / capital : 0m;
        return new AnalyticsDto(
            await currency.ReadAsync(cancellationToken).ConfigureAwait(false),
            Math.Round(capital, 2, MidpointRounding.AwayFromZero),
            Math.Round(turnover, 4, MidpointRounding.AwayFromZero),
            turnover > 0m ? Math.Round(365m / turnover, 1, MidpointRounding.AwayFromZero) : 0m,
            Math.Round(cogs, 2, MidpointRounding.AwayFromZero),
            Math.Round(capital, 2, MidpointRounding.AwayFromZero),
            SlowStock.Summarize(ageing),
            Math.Round(safety, 2, MidpointRounding.AwayFromZero));
    }
}
