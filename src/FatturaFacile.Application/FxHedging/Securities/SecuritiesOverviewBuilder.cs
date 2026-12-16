// <copyright file="SecuritiesOverviewBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>
/// Builds the KPIs of the portfolio (Laravel "SecuritiesService::overview"): market value at the clean price, accrued coupon, unrealised result,
/// income and yield, per currency, per asset class and in the reporting currency. Positions in a currency without a rate are listed and left out of
/// the reporting totals.
/// </summary>
/// <param name="holdings">The positions.</param>
/// <param name="executor">The query executor.</param>
/// <param name="profile">The tenant profile.</param>
/// <param name="rates">The rate book.</param>
public sealed class SecuritiesOverviewBuilder(IRepository<FxSecuritiesHolding> holdings, IQueryExecutor executor, FxTenantProfile profile, FxRateBook rates)
{
    private const decimal Percent = 100m;

    /// <summary>Builds the overview of the open positions as they are in the unit of work.</summary>
    /// <param name="asOf">The day of the conversion rates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overview.</returns>
    public async Task<SecuritiesOverviewDto> BuildAsync(DateOnly asOf, CancellationToken cancellationToken)
    {
        var facts = await profile.LoadAsync(cancellationToken).ConfigureAwait(false);
        var open = await executor.ToListAsync(holdings.Query().Where(h => h.Status == FxHoldingStatuses.Open), cancellationToken).ConfigureAwait(false);
        var byCurrency = new Dictionary<string, Accumulator>(StringComparer.Ordinal);
        var byClass = new Dictionary<string, Accumulator>(StringComparer.Ordinal);
        var totals = new Accumulator();
        var unconverted = new List<string>();
        foreach (var holding in open)
        {
            var values = Values(holding);
            Bucket(byCurrency, holding.Currency).Add(values, 1m);
            var rate = await rates.SpotAsync(holding.Currency, facts.ReportingCurrency, asOf, cancellationToken).ConfigureAwait(false);
            if (rate is not { } factor)
            {
                if (!unconverted.Contains(holding.Currency, StringComparer.Ordinal))
                {
                    unconverted.Add(holding.Currency);
                }

                continue;
            }

            Bucket(byClass, holding.AssetClass).Add(values, factor);
            totals.Add(values, factor);
        }

        return new SecuritiesOverviewDto
        {
            AsOf = asOf,
            ReportingCurrency = facts.ReportingCurrency,
            Positions = open.Count,
            Totals = Totals(totals),
            ByCurrency = byCurrency.ToDictionary(p => p.Key, p => p.Value.ToDto(), StringComparer.Ordinal),
            ByAssetClass = byClass.ToDictionary(p => p.Key, p => p.Value.ToDto(), StringComparer.Ordinal),
            CurrenciesWithoutRate = unconverted,
        };
    }

    private static Accumulator Bucket(Dictionary<string, Accumulator> buckets, string key)
    {
        if (!buckets.TryGetValue(key, out var bucket))
        {
            bucket = new Accumulator();
            buckets[key] = bucket;
        }

        return bucket;
    }

    private static decimal[] Values(FxSecuritiesHolding holding) =>
    [
        FxSecuritiesMath.Amount(holding.AssetClass, holding.QuantityNominal, holding.CurrentMarketPrice),
        holding.AccruedCouponRateo,
        FxSecuritiesMath.Amount(holding.AssetClass, holding.QuantityNominal, holding.AveragePurchasePrice),
        holding.UnrealizedPnl,
        holding.RealizedPnl,
        FxSecuritiesMath.AnnualIncome(holding.AssetClass, holding.QuantityNominal, holding.CouponRate),
        holding.IncomeReceived,
    ];

    private static OverviewTotalsDto Totals(Accumulator sum) => new()
    {
        MarketValue = FxFormat.Money(sum.Amounts[0]),
        AccruedRateo = FxFormat.Money(sum.Amounts[1]),
        Cost = FxFormat.Money(sum.Amounts[2]),
        UnrealizedPnl = FxFormat.Money(sum.Amounts[3]),
        RealizedPnl = FxFormat.Money(sum.Amounts[4]),
        AnnualIncome = FxFormat.Money(sum.Amounts[5]),
        IncomeReceived = FxFormat.Money(sum.Amounts[6]),
        TotalValue = FxFormat.Money(sum.Amounts[0] + sum.Amounts[1]),
        YieldPercent = Yield(sum.Amounts[5], sum.Amounts[0]),
    };

    private static decimal? Yield(decimal income, decimal value) =>
        value == 0m ? null : FxFormat.Round(income / value * Percent, FxFormat.PercentDecimals);

    private sealed class Accumulator
    {
        public decimal[] Amounts { get; } = new decimal[7];

        public int Positions { get; private set; }

        public void Add(decimal[] values, decimal factor)
        {
            for (var i = 0; i < Amounts.Length; i++)
            {
                Amounts[i] += values[i] * factor;
            }

            Positions++;
        }

        public OverviewBucketDto ToDto() => new()
        {
            Positions = Positions,
            MarketValue = FxFormat.Money(Amounts[0]),
            AccruedRateo = FxFormat.Money(Amounts[1]),
            Cost = FxFormat.Money(Amounts[2]),
            UnrealizedPnl = FxFormat.Money(Amounts[3]),
            RealizedPnl = FxFormat.Money(Amounts[4]),
            AnnualIncome = FxFormat.Money(Amounts[5]),
            IncomeReceived = FxFormat.Money(Amounts[6]),
            YieldPercent = Yield(Amounts[5], Amounts[0]),
        };
    }
}
