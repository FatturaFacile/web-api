// <copyright file="FxRateBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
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
