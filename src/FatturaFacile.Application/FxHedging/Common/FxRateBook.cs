// <copyright file="FxRateBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>
/// Looks up the FX spot rates (Laravel "MarketRateService::spot"): the rows of the company win over the baseline and a manual rate wins over a
/// feed rate of the same day. A spot is found directly, inverted, or crossed through EUR, CHF or USD.
/// </summary>
/// <param name="rates">The market rates.</param>
/// <param name="executor">The query executor.</param>
public sealed class FxRateBook(IRepository<FxMarketRate> rates, IQueryExecutor executor)
{
    private static readonly string[] Pivots = ["EUR", "CHF", "USD"];

    /// <summary>Computes the covered interest parity forward, F = S x (1 + r_quote x T) / (1 + r_base x T), with simple interest on ACT/365.</summary>
    /// <param name="spot">The spot rate.</param>
    /// <param name="baseCurrency">The base currency.</param>
    /// <param name="quoteCurrency">The quote currency.</param>
    /// <param name="days">The days to the maturity.</param>
    /// <returns>The forward rate.</returns>
    public static decimal ParityForward(decimal spot, string baseCurrency, string quoteCurrency, int days)
    {
        var time = days / 365m;
        var quoteGrowth = 1m + (FxHedgingDefaults.InterestRate(quoteCurrency) / 100m * time);
        var baseGrowth = 1m + (FxHedgingDefaults.InterestRate(baseCurrency) / 100m * time);
        return FxFormat.Rate(spot * quoteGrowth / baseGrowth);
    }

    /// <summary>Finds the spot of a pair on a day, or the latest one before it.</summary>
    /// <param name="baseCurrency">The base currency.</param>
    /// <param name="quoteCurrency">The quote currency.</param>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate of one base unit in the quote currency, or <see langword="null"/> when none is stored.</returns>
    public Task<decimal?> SpotAsync(string baseCurrency, string quoteCurrency, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(baseCurrency);
        ArgumentNullException.ThrowIfNull(quoteCurrency);
        return SpotCoreAsync(baseCurrency.ToUpperInvariant(), quoteCurrency.ToUpperInvariant(), date, cancellationToken);
    }

    /// <summary>Finds the spot of a pair on a day, or refuses when none is stored.</summary>
    /// <param name="baseCurrency">The base currency.</param>
    /// <param name="quoteCurrency">The quote currency.</param>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate of one base unit in the quote currency.</returns>
    /// <exception cref="BusinessRuleViolationException">No rate is stored.</exception>
    public async Task<decimal> RequireSpotAsync(string baseCurrency, string quoteCurrency, DateOnly date, CancellationToken cancellationToken)
    {
        var spot = await SpotAsync(baseCurrency, quoteCurrency, date, cancellationToken).ConfigureAwait(false);
        return spot ?? throw FxHedgingErrors.RateUnavailable(
            baseCurrency.ToUpperInvariant() + "/" + quoteCurrency.ToUpperInvariant(),
            date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Finds the forward rate of a maturity (Laravel "MarketRateService::forward"): interpolated on the stored forward points of the latest day that has
    /// some (observable), or, without points that reach the maturity, from the covered interest rate parity (not observable: level 3 of the hierarchy).
    /// </summary>
    /// <param name="baseCurrency">The base currency.</param>
    /// <param name="quoteCurrency">The quote currency.</param>
    /// <param name="date">The valuation day.</param>
    /// <param name="maturity">The maturity day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The spot, the forward and whether the forward is observable.</returns>
    /// <exception cref="BusinessRuleViolationException">No spot is stored.</exception>
    public Task<FxForwardQuote> ForwardAsync(string baseCurrency, string quoteCurrency, DateOnly date, DateOnly maturity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(baseCurrency);
        ArgumentNullException.ThrowIfNull(quoteCurrency);
        return ForwardCoreAsync(baseCurrency.ToUpperInvariant(), quoteCurrency.ToUpperInvariant(), date, maturity, cancellationToken);
    }

    private async Task<FxForwardQuote> ForwardCoreAsync(string from, string to, DateOnly date, DateOnly maturity, CancellationToken cancellationToken)
    {
        var spot = await RequireSpotAsync(from, to, date, cancellationToken).ConfigureAwait(false);
        var days = Math.Max(0, maturity.DayNumber - date.DayNumber);
        if (days == 0)
        {
            return new FxForwardQuote(spot, FxFormat.Rate(spot), Observable: true);
        }

        var points = await CurveAsync(from, to, date, cancellationToken).ConfigureAwait(false);
        points[0] = spot;
        var last = points.Keys.Max();
        if (points.Count >= 2 && days <= last)
        {
            var lower = points.Keys.Where(t => t <= days).Max();
            var upper = points.Keys.Where(t => t >= days).Min();
            if (upper == lower)
            {
                return new FxForwardQuote(spot, FxFormat.Rate(points[lower]), Observable: true);
            }

            var weight = (days - lower) / (decimal)(upper - lower);
            return new FxForwardQuote(spot, FxFormat.Rate(points[lower] + ((points[upper] - points[lower]) * weight)), Observable: true);
        }

        return new FxForwardQuote(spot, ParityForward(spot, from, to, days), Observable: false);
    }

    private async Task<SortedDictionary<int, decimal>> CurveAsync(string from, string to, DateOnly date, CancellationToken cancellationToken)
    {
        foreach (var (pairBase, pairQuote, invert) in new[] { (from, to, false), (to, from, true) })
        {
            var newest = rates.Query()
                .Where(r => r.BaseCurrency == pairBase && r.QuoteCurrency == pairQuote && r.TenorDays > 0 && r.RateDate <= date)
                .OrderByDescending(r => r.RateDate)
                .Take(1);
            var found = await executor.ToListAsync(newest, cancellationToken).ConfigureAwait(false);
            if (found.Count == 0)
            {
                continue;
            }

            var day = found[0].RateDate;
            var query = rates.Query()
                .Where(r => r.BaseCurrency == pairBase && r.QuoteCurrency == pairQuote && r.TenorDays > 0 && r.RateDate == day)
                .OrderByDescending(r => r.IsManual)
                .ThenBy(r => r.TenantId == null ? 1 : 0);
            var points = new SortedDictionary<int, decimal>();
            foreach (var row in await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false))
            {
                _ = points.TryAdd(row.TenorDays, invert ? 1m / row.Rate : row.Rate);
            }

            return points;
        }

        return [];
    }

    private async Task<decimal?> SpotCoreAsync(string from, string to, DateOnly date, CancellationToken cancellationToken)
    {
        if (string.Equals(from, to, StringComparison.Ordinal))
        {
            return 1m;
        }

        if (await DirectAsync(from, to, date, cancellationToken).ConfigureAwait(false) is { } direct)
        {
            return direct;
        }

        foreach (var pivot in Pivots.Where(p => !string.Equals(p, from, StringComparison.Ordinal) && !string.Equals(p, to, StringComparison.Ordinal)))
        {
            var first = await DirectAsync(from, pivot, date, cancellationToken).ConfigureAwait(false);
            var second = await DirectAsync(pivot, to, date, cancellationToken).ConfigureAwait(false);
            if (first is { } left && second is { } right)
            {
                return FxFormat.Rate(left * right);
            }
        }

        return null;
    }

    private async Task<decimal?> DirectAsync(string from, string to, DateOnly date, CancellationToken cancellationToken)
    {
        if (await LatestAsync(from, to, date, cancellationToken).ConfigureAwait(false) is { } row)
        {
            return FxFormat.Rate(row.Rate);
        }

        var inverse = await LatestAsync(to, from, date, cancellationToken).ConfigureAwait(false);
        return inverse is { Rate: > 0m } ? FxFormat.Rate(1m / inverse.Rate) : null;
    }

    private async Task<FxMarketRate?> LatestAsync(string pairBase, string pairQuote, DateOnly date, CancellationToken cancellationToken)
    {
        var query = rates.Query()
            .Where(r => r.BaseCurrency == pairBase && r.QuoteCurrency == pairQuote && r.TenorDays == 0 && r.RateDate <= date)
            .OrderByDescending(r => r.RateDate)
            .ThenByDescending(r => r.IsManual)
            .ThenBy(r => r.TenantId == null ? 1 : 0)
            .Take(1);
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : found[0];
    }
}
