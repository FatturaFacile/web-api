// <copyright file="IntrastatPeriodicityAdvisor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Measures the intra-community operations of the four quarters before a quarter, category by category, on the invoices, and applies
/// the thresholds of <see cref="IntrastatPeriodicityRules"/>. Only the rows that can be told apart are counted (product profile or
/// CN8 code); the rest is returned apart.
/// </summary>
/// <param name="reader">The reader of the invoices.</param>
/// <param name="profiles">The INTRASTAT profiles of the products.</param>
public sealed class IntrastatPeriodicityAdvisor(IntrastatSourceReader reader, IRepository<IntrastatProductProfile> profiles)
{
    private const int QuartersMeasured = 4;

    private static readonly string[] AdviceNotes =
    [
        "A quarterly filer that exceeds the ceiling during a quarter files monthly from the following month, with the lists of the months already elapsed marked by content code 8 or 9.",
        "A quarterly filer may choose monthly lists for the whole calendar year.",
    ];

    /// <summary>Advises the periodicity from a quarter on.</summary>
    /// <param name="year">The year of the quarter.</param>
    /// <param name="quarter">The quarter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The advice.</returns>
    public async Task<IntrastatPeriodicityAdviceDto> AdviseAsync(int year, int quarter, CancellationToken cancellationToken)
    {
        var kinds = (await profiles.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.ProductId)
            .ToDictionary(g => g.Key, g => g.OrderBy(p => p.Id).First().SupplyKind);
        var window = Enumerable.Range(0, QuartersMeasured)
            .Select(step => (year * 4) + (quarter - 1) - QuartersMeasured + step)
            .Select(index => (Year: index / 4, Quarter: (index % 4) + 1))
            .ToList();

        var measured = new List<(int Year, int Quarter, Totals Sales, Totals Purchases)>();
        foreach (var (measuredYear, measuredQuarter) in window)
        {
            var (from, to) = IntrastatGenerator.WindowOf(measuredYear, IntrastatPeriodicities.Quarterly, measuredQuarter);
            var sales = await MeasureAsync(IntrastatFlows.Sales, from, to, kinds, cancellationToken).ConfigureAwait(false);
            var purchases = await MeasureAsync(IntrastatFlows.Purchases, from, to, kinds, cancellationToken).ConfigureAwait(false);
            measured.Add((measuredYear, measuredQuarter, sales, purchases));
        }

        var first = new DateOnly(year - 1, 1, 1);
        var last = new DateOnly(year - 1, 12, 31);
        var dispatches = (await MeasureAsync(IntrastatFlows.Sales, first, last, kinds, cancellationToken).ConfigureAwait(false)).Goods;
        var arrivals = (await MeasureAsync(IntrastatFlows.Purchases, first, last, kinds, cancellationToken).ConfigureAwait(false)).Goods;

        List<IntrastatQuarterTotalDto> Series(Func<Totals, long> amount, bool sales) =>
            measured.ConvertAll(m => new IntrastatQuarterTotalDto(m.Year, m.Quarter, amount(sales ? m.Sales : m.Purchases)));

        var goodsSales = Series(t => t.Goods, sales: true);
        var servicesSales = Series(t => t.Services, sales: true);
        var goodsPurchases = Series(t => t.Goods, sales: false);
        var servicesPurchases = Series(t => t.Services, sales: false);
        var goodsPurchasesThreshold = IntrastatPeriodicityRules.GoodsPurchasesThreshold(year);

        return new IntrastatPeriodicityAdviceDto(
            year,
            quarter,
            [.. window.Select(w => string.Create(CultureInfo.InvariantCulture, $"{w.Year}-Q{w.Quarter}"))],
            new IntrastatSalesAdviceDto(
                "INTRA-1 bis",
                goodsSales,
                PeriodicityOf(goodsSales),
                IntrastatPeriodicityRules.SalesQuarterlyCeiling,
                goodsSales.Exists(t => t.TotalEur >= IntrastatPeriodicityRules.SalesStatisticalDataThreshold),
                IntrastatPeriodicityRules.SalesStatisticalDataThreshold),
            new IntrastatSalesAdviceDto("INTRA-1 quater", servicesSales, PeriodicityOf(servicesSales), IntrastatPeriodicityRules.SalesQuarterlyCeiling, StatisticalDataRequired: null, StatisticalDataThreshold: null),
            new IntrastatPurchasesAdviceDto("INTRA-2 bis", goodsPurchases, goodsPurchases.Exists(t => t.TotalEur >= goodsPurchasesThreshold), goodsPurchasesThreshold, StatisticalOnly: true),
            new IntrastatPurchasesAdviceDto(
                "INTRA-2 quater",
                servicesPurchases,
                servicesPurchases.Exists(t => t.TotalEur >= IntrastatPeriodicityRules.ServicesReceivedMonthlyThreshold),
                IntrastatPeriodicityRules.ServicesReceivedMonthlyThreshold,
                StatisticalOnly: true),
            new IntrastatAnnualFlowsDto(
                year - 1,
                dispatches,
                arrivals,
                dispatches > IntrastatPeriodicityRules.AnnualFlowsForExtendedStatistics,
                arrivals > IntrastatPeriodicityRules.AnnualFlowsForExtendedStatistics),
            new Dictionary<string, long>(StringComparer.Ordinal)
            {
                [IntrastatFlows.Sales] = measured.Sum(m => m.Sales.Unclassified),
                [IntrastatFlows.Purchases] = measured.Sum(m => m.Purchases.Unclassified),
            },
            AdviceNotes);
    }

    private static string PeriodicityOf(List<IntrastatQuarterTotalDto> totals) =>
        totals.Exists(t => t.TotalEur > IntrastatPeriodicityRules.SalesQuarterlyCeiling) ? IntrastatPeriodicities.Monthly : IntrastatPeriodicities.Quarterly;

    private async Task<Totals> MeasureAsync(string flow, DateOnly from, DateOnly to, Dictionary<Guid, string> kinds, CancellationToken cancellationToken)
    {
        var batch = await reader.ReadAsync(flow, from, to, cancellationToken).ConfigureAwait(false);
        long goods = 0;
        long services = 0;
        long unclassified = 0;
        foreach (var row in batch.Lines)
        {
            var kind = row.ProductId is { } id && kinds.TryGetValue(id, out var known) ? known : null;
            kind ??= row.Cn8 is null ? null : IntrastatSupplyKinds.Goods;
            switch (kind)
            {
                case IntrastatSupplyKinds.Goods:
                    goods += row.AmountEur;
                    break;
                case IntrastatSupplyKinds.Services:
                    services += row.AmountEur;
                    break;
                default:
                    unclassified += row.AmountEur;
                    break;
            }
        }

        return new Totals(goods, services, unclassified);
    }

    private sealed record Totals(long Goods, long Services, long Unclassified);
}
