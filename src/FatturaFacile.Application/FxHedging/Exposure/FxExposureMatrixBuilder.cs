// <copyright file="FxExposureMatrixBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.FxHedging.Common;

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>
/// The net currency exposure and hedge ratio per currency and monthly maturity bucket (Laravel "ExposureMatrixBuilder"). Net exposure = bank balances +
/// open receivables + confirmed sales orders - open payables - confirmed purchase orders. A hedging position is signed (positive: long the currency, as
/// a forward that buys it; negative: short). The hedge ratio is the part of the net exposure offset by a position of the opposite sign; a position in
/// the same direction as the exposure increases the uncovered amount. Items dated before the as-of month fall in the first bucket, those beyond the
/// horizon in the last.
/// </summary>
public static class FxExposureMatrixBuilder
{
    private const decimal Percent = 100m;

    /// <summary>Builds the matrix.</summary>
    /// <param name="items">The positions of the company; the kind gives the sign.</param>
    /// <param name="hedges">The signed positions of the active hedges.</param>
    /// <param name="asOf">The day the exposure is computed for.</param>
    /// <param name="horizonMonths">The months after the first one.</param>
    /// <param name="reportingCurrency">The reporting currency.</param>
    /// <param name="currencies">The currencies shown even without a movement.</param>
    /// <param name="policy">The hedge ratio policy, in percent.</param>
    /// <returns>The matrix.</returns>
    public static FxExposureMatrix Build(
        IReadOnlyList<FxExposureItem> items,
        IReadOnlyList<FxHedgePosition> hedges,
        DateOnly asOf,
        int horizonMonths,
        string reportingCurrency,
        IReadOnlyList<string> currencies,
        ExposurePolicyDto policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        var minRatio = policy.MinRatio;
        var maxRatio = policy.MaxRatio;
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(hedges);
        ArgumentNullException.ThrowIfNull(reportingCurrency);
        ArgumentNullException.ThrowIfNull(currencies);
        var start = new DateOnly(asOf.Year, asOf.Month, 1);
        var months = Enumerable.Range(0, horizonMonths + 1).Select(i => start.AddMonths(i).ToString("yyyy-MM", CultureInfo.InvariantCulture)).ToList();
        var cells = new SortedDictionary<string, Dictionary<int, Cell>>(StringComparer.Ordinal);
        foreach (var currency in currencies)
        {
            _ = Currency(cells, currency.ToUpperInvariant());
        }

        foreach (var item in items)
        {
            var cell = CellOf(Currency(cells, item.Currency.ToUpperInvariant()), Bucket(item.Date, start, horizonMonths));
            cell.Items[item.Kind] = cell.Items.GetValueOrDefault(item.Kind) + item.Amount;
        }

        foreach (var hedge in hedges)
        {
            CellOf(Currency(cells, hedge.Currency.ToUpperInvariant()), Bucket(hedge.Date, start, horizonMonths)).Hedge += hedge.Amount;
        }

        var result = new SortedDictionary<string, ExposureCurrencyDto>(StringComparer.Ordinal);
        foreach (var (currency, byMonth) in cells)
        {
            var isReporting = string.Equals(currency, reportingCurrency.ToUpperInvariant(), StringComparison.Ordinal);
            var rows = new List<ExposureRowDto>();
            var totals = new ExposureRowDto { Month = "total" };
            for (var index = 0; index < months.Count; index++)
            {
                var cell = byMonth.GetValueOrDefault(index) ?? new Cell();
                var row = Row(months[index], cell, isReporting, minRatio, maxRatio);
                rows.Add(row);
                totals = totals with
                {
                    BankBalance = totals.BankBalance + row.BankBalance,
                    Receivables = totals.Receivables + row.Receivables,
                    SalesOrders = totals.SalesOrders + row.SalesOrders,
                    Payables = totals.Payables + row.Payables,
                    PurchaseOrders = totals.PurchaseOrders + row.PurchaseOrders,
                    NetExposure = totals.NetExposure + row.NetExposure,
                    ForwardCoverage = totals.ForwardCoverage + row.ForwardCoverage,
                    UncoveredExposure = totals.UncoveredExposure + row.UncoveredExposure,
                };
            }

            result[currency] = new ExposureCurrencyDto { IsReporting = isReporting, Rows = rows, Totals = Finish(totals, isReporting, minRatio, maxRatio) };
        }

        return new FxExposureMatrix(months, result);
    }

    private static Dictionary<int, Cell> Currency(SortedDictionary<string, Dictionary<int, Cell>> cells, string name)
    {
        if (!cells.TryGetValue(name, out var found))
        {
            found = [];
            cells[name] = found;
        }

        return found;
    }

    private static Cell CellOf(Dictionary<int, Cell> byMonth, int bucket)
    {
        if (!byMonth.TryGetValue(bucket, out var cell))
        {
            cell = new();
            byMonth[bucket] = cell;
        }

        return cell;
    }

    private static int Bucket(DateOnly date, DateOnly start, int horizon)
    {
        var difference = ((date.Year - start.Year) * 12) + (date.Month - start.Month);
        return Math.Max(0, Math.Min(horizon, difference));
    }

    private static ExposureRowDto Row(string month, Cell cell, bool isReporting, decimal min, decimal max)
    {
        var bank = FxFormat.Money(cell.Items.GetValueOrDefault(FxExposureKinds.Bank));
        var receivables = FxFormat.Money(cell.Items.GetValueOrDefault(FxExposureKinds.Receivable));
        var salesOrders = FxFormat.Money(cell.Items.GetValueOrDefault(FxExposureKinds.SalesOrder));
        var payables = FxFormat.Money(cell.Items.GetValueOrDefault(FxExposureKinds.Payable));
        var purchaseOrders = FxFormat.Money(cell.Items.GetValueOrDefault(FxExposureKinds.PurchaseOrder));
        var net = FxFormat.Money(bank + receivables + salesOrders - (payables + purchaseOrders));
        var forward = FxFormat.Money(cell.Hedge);
        var row = new ExposureRowDto
        {
            Month = month,
            BankBalance = bank,
            Receivables = receivables,
            SalesOrders = salesOrders,
            Payables = payables,
            PurchaseOrders = purchaseOrders,
            NetExposure = net,
            ForwardCoverage = forward,
            UncoveredExposure = FxFormat.Money(net + forward),
        };
        return Finish(row, isReporting, min, max);
    }

    private static ExposureRowDto Finish(ExposureRowDto row, bool isReporting, decimal min, decimal max)
    {
        var net = row.NetExposure;
        var hedge = row.ForwardCoverage;
        if (isReporting)
        {
            return row with { HedgeRatio = null, Status = FxExposureStatuses.Reporting };
        }

        if (net == 0m)
        {
            return row with { HedgeRatio = null, Status = hedge == 0m ? FxExposureStatuses.NoExposure : FxExposureStatuses.OverHedged };
        }

        var opposite = (net < 0m && hedge > 0m) || (net > 0m && hedge < 0m);
        var ratio = opposite ? Math.Round(Math.Abs(hedge) / Math.Abs(net) * Percent, 2, MidpointRounding.AwayFromZero) : 0m;
        var status = FxExposureStatuses.WithinPolicy;
        if (ratio < min)
        {
            status = FxExposureStatuses.UnderHedged;
        }
        else if (ratio > max)
        {
            status = FxExposureStatuses.OverHedged;
        }

        return row with { HedgeRatio = ratio, Status = status };
    }

    private sealed class Cell
    {
        public Dictionary<string, decimal> Items { get; } = [with(StringComparer.Ordinal)];

        public decimal Hedge { get; set; }
    }
}
