// <copyright file="ExchangeRateUpsert.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Settings.ExchangeRates;

/// <summary>Stores the quotes of a feed as the reference rates of a day: a pair already stored that day takes the new value.</summary>
public static class ExchangeRateUpsert
{
    /// <summary>Stores the quotes; the caller saves the changes.</summary>
    /// <param name="rates">The exchange rates.</param>
    /// <param name="quotes">The quotes of the feed.</param>
    /// <param name="day">The day the quotes apply to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of quotes stored.</returns>
    public static Task<int> ApplyAsync(IRepository<ExchangeRate> rates, IReadOnlyList<ExchangeRateQuote> quotes, DateOnly day, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rates);
        ArgumentNullException.ThrowIfNull(quotes);
        return ApplyCoreAsync(rates, quotes, day, cancellationToken);
    }

    private static async Task<int> ApplyCoreAsync(IRepository<ExchangeRate> rates, IReadOnlyList<ExchangeRateQuote> quotes, DateOnly day, CancellationToken cancellationToken)
    {
        var existing = (await rates.ListAsync(r => r.EffectiveDate == day, cancellationToken).ConfigureAwait(false)).Where(r => r.IsReferenceRate).ToList();
        var byPair = existing.ToDictionary(r => (r.Source, r.Target));

        foreach (var quote in quotes)
        {
            if (byPair.TryGetValue((quote.Source, quote.Target), out var rate))
            {
                rate.ChangeRate(quote.Rate);

                // Only a stored rate needs it: one created by this run is already tracked as new.
                if (existing.Contains(rate))
                {
                    rates.Update(rate);
                }

                continue;
            }

            var created = new ExchangeRate(quote.Source, quote.Target, day, quote.Rate);
            await rates.AddAsync(created, cancellationToken).ConfigureAwait(false);
            byPair[(created.Source, created.Target)] = created;
        }

        return quotes.Count;
    }
}
