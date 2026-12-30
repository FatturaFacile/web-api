// <copyright file="GenerateDemandForecastCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Forecasting;

/// <summary>
/// Handles <see cref="GenerateDemandForecastCommand"/>: level, trend and yearly seasonality of the last 24 months of sales, the lead
/// time of the purchase history (else of the reorder rule, else seven days), and the safety stock and reorder point of both.
/// </summary>
/// <param name="sales">The demand.</param>
/// <param name="leadTimes">The purchase history.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="rules">The reorder rules.</param>
/// <param name="forecasts">The forecasts.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GenerateDemandForecastCommandHandler(
    SalesDemandReader sales,
    SupplierLeadTimeReader leadTimes,
    IRepository<StockItem> stockItems,
    IRepository<StockReorderRule> rules,
    IRepository<SkuDemandForecast> forecasts,
    IDateTimeProvider clock,
    IMapper mapper) : IRequestHandler<GenerateDemandForecastCommand, IReadOnlyList<SkuDemandForecastDto>>
{
    private const int MinimumActiveMonths = 3;

    private const int SeasonLength = 12;

    private const double DaysPerMonth = 30d;

    /// <inheritdoc/>
    public Task<IReadOnlyList<SkuDemandForecastDto>> Handle(GenerateDemandForecastCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Round(double value, int decimals) => Math.Round((decimal)value, decimals, MidpointRounding.AwayFromZero);

    private static (double Mean, double StdDev) Statistics(IReadOnlyList<int> values)
    {
        var mean = values.Average();
        var variance = values.Count > 1 ? values.Sum(v => Math.Pow(v - mean, 2)) / (values.Count - 1) : 0d;
        return (mean, Math.Sqrt(variance));
    }

    private static void Fill(SkuDemandForecast record, DemandModelResult result, int periods, double z, (double Mean, double StdDev) lead)
    {
        var predicted = result.Predictions.Sum();
        var margin = NormalDistribution.Z80 * result.ResidualStdDev * Math.Sqrt(periods);
        var perDay = result.Predictions[0] / DaysPerMonth;
        var deviationPerDay = result.ResidualStdDev / Math.Sqrt(DaysPerMonth);

        // SS = Z * sqrt(LT * sigma_D^2 + D^2 * sigma_LT^2); ROP = D * LT + SS.
        var safety = z * Math.Sqrt((lead.Mean * Math.Pow(deviationPerDay, 2)) + (Math.Pow(perDay, 2) * Math.Pow(lead.StdDev, 2)));
        record.ForecastPeriodEnd = record.ForecastPeriodStart.AddMonths(periods).AddDays(-1);
        record.PredictedDemandQty = Round(predicted, 4);
        record.ConfidenceLowerBound = Round(Math.Max(0d, predicted - margin), 4);
        record.ConfidenceUpperBound = Round(predicted + margin, 4);
        record.RecommendedReorderPoint = Round((perDay * lead.Mean) + safety, 4);
        record.RecommendedSafetyStock = Round(safety, 4);
        record.SeasonalityIndex = Round(result.SeasonalityIndex, 4);
        record.SupplierLeadTimeAvgDays = Round(lead.Mean, 2);
        record.SupplierLeadTimeStdDevDays = Round(lead.StdDev, 2);
        record.Model = result.Model;
        record.AppliedToWmsAt = null;
    }

    private async Task<IReadOnlyList<SkuDemandForecastDto>> HandleCoreAsync(GenerateDemandForecastCommand command, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var periodStart = new DateOnly(today.Year, today.Month, 1);
        var historyStart = periodStart.AddMonths(-ForecastingRules.DemandHistoryMonths);
        var periods = command.PeriodsAhead ?? 1;
        var z = command.ServiceLevel is { } level ? NormalDistribution.Quantile((double)level) : NormalDistribution.Z95;
        var demand = await sales.ReadAsync(historyStart, periodStart.AddDays(-1), command.ProductId, cancellationToken).ConfigureAwait(false);
        var groups = demand
            .Where(l => command.WarehouseId is null || l.WarehouseId == command.WarehouseId)
            .GroupBy(l => (l.ProductId, l.WarehouseId))
            .OrderBy(g => g.Key.ProductId)
            .ThenBy(g => g.Key.WarehouseId)
            .ToList();
        if (groups.Count == 0)
        {
            return [];
        }

        var lead = await leadTimes.ReadAsync(historyStart, cancellationToken).ConfigureAwait(false);
        var existing = (await forecasts.ListAsync(f => f.ForecastPeriodStart == periodStart, cancellationToken).ConfigureAwait(false))
            .ToLookup(f => (f.ProductId, f.WarehouseId));
        List<SkuDemandForecast> records = [];
        foreach (var group in groups)
        {
            var months = group.GroupBy(l => (l.Date.Year, l.Date.Month)).ToDictionary(g => g.Key, g => (double)g.Sum(l => l.Quantity));
            if (!months.Values.Where(q => q > 0d).Skip(MinimumActiveMonths - 1).Any())
            {
                continue;
            }

            var series = Enumerable.Range(0, ForecastingRules.DemandHistoryMonths)
                .Select(historyStart.AddMonths)
                .Select(m => months.GetValueOrDefault((m.Year, m.Month)))
                .ToList();
            var (leadTime, leadDeviation) = lead[group.Key.ProductId].ToList() is { Count: > 0 } observed
                ? Statistics(observed)
                : (await ConfiguredLeadTimeAsync(group.Key.ProductId, group.Key.WarehouseId, cancellationToken).ConfigureAwait(false), 0d);

            var record = existing[group.Key].FirstOrDefault();
            var known = record is not null;
            record ??= new SkuDemandForecast { ProductId = group.Key.ProductId, WarehouseId = group.Key.WarehouseId, ForecastPeriodStart = periodStart };
            Fill(record, HoltWinters.Forecast(series, SeasonLength, periods), periods, z, (leadTime, leadDeviation));
            if (known)
            {
                forecasts.Update(record);
            }
            else
            {
                await forecasts.AddAsync(record, cancellationToken).ConfigureAwait(false);
            }

            records.Add(record);
        }

        return [.. records.Select(mapper.Map<SkuDemandForecastDto>)];
    }

    private async Task<double> ConfiguredLeadTimeAsync(Guid productId, Guid warehouseId, CancellationToken cancellationToken)
    {
        var items = await stockItems.ListAsync(i => i.ProductId == productId, cancellationToken).ConfigureAwait(false);
        if (items.OrderBy(i => i.Id).FirstOrDefault() is not { } item)
        {
            return StockReorderRule.DefaultLeadTimeDays;
        }

        var found = await rules.ListAsync(r => r.StockItemId == item.Id && r.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? StockReorderRule.DefaultLeadTimeDays : found[0].LeadTimeDays;
    }
}
