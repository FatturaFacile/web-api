// <copyright file="TaxCurrencyConverter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>
/// Converts amounts with the stored euro reference rates; a day without a publication takes the latest earlier rate of the week before.
/// </summary>
/// <param name="rates">The rates.</param>
public sealed class TaxCurrencyConverter(IRepository<TaxEngineExchangeRate> rates)
{
    private const int MaxAgeDays = 7;

    /// <summary>Converts an amount to euro.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="day">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The euro amount, or <see langword="null"/> when no rate is published.</returns>
    public async Task<decimal?> ToEurAsync(decimal amount, string currency, DateOnly day, CancellationToken cancellationToken)
    {
        var rate = await RateAsync(currency, day, cancellationToken).ConfigureAwait(false);
        return rate is { } perEur ? Math.Round(amount / perEur, 2, MidpointRounding.AwayFromZero) : null;
    }

    /// <summary>
    /// Converts an amount to francs. The franc figure only feeds the mail-order threshold, so a day without a franc rate gives zero.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="day">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The franc amount, or <see langword="null"/> when no rate of the currency of the amount is published.</returns>
    public async Task<decimal?> ToChfAsync(decimal amount, string currency, DateOnly day, CancellationToken cancellationToken)
    {
        if (string.Equals(currency, "CHF", StringComparison.Ordinal))
        {
            return amount;
        }

        if (await ToEurAsync(amount, currency, day, cancellationToken).ConfigureAwait(false) is not { } euro)
        {
            return null;
        }

        var chf = await RateAsync("CHF", day, cancellationToken).ConfigureAwait(false);
        return chf is { } perEur ? Math.Round(euro * perEur, 2, MidpointRounding.AwayFromZero) : 0m;
    }

    private async Task<decimal?> RateAsync(string currency, DateOnly day, CancellationToken cancellationToken)
    {
        if (string.Equals(currency, "EUR", StringComparison.Ordinal))
        {
            return 1m;
        }

        var oldest = day.AddDays(-MaxAgeDays);
        var found = await rates.ListAsync(r => r.Currency == currency && r.RateDate <= day && r.RateDate >= oldest, cancellationToken).ConfigureAwait(false);
        return found.OrderByDescending(r => r.RateDate).FirstOrDefault()?.RatePerEur;
    }
}
