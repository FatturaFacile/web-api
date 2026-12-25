// <copyright file="GeoPriceCurrencyConverter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Converts prices with the stored euro reference rates; a day without a publication takes the latest rate of the week before.</summary>
/// <param name="rates">The rates.</param>
public sealed class GeoPriceCurrencyConverter(IRepository<TaxEngineExchangeRate> rates)
{
    private const int MaxAgeDays = 7;

    /// <summary>Converts an amount.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="from">The currency of the amount.</param>
    /// <param name="to">The wanted currency.</param>
    /// <param name="day">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The converted amount, with four decimals.</returns>
    /// <exception cref="BusinessRuleViolationException">A rate is missing.</exception>
    public Task<decimal> ConvertAsync(decimal amount, string from, string to, DateOnly day, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        return string.Equals(from, to, StringComparison.OrdinalIgnoreCase)
            ? Task.FromResult(amount)
            : ConvertCoreAsync(amount, from.ToUpperInvariant(), to.ToUpperInvariant(), day, cancellationToken);
    }

    private async Task<decimal> ConvertCoreAsync(decimal amount, string from, string to, DateOnly day, CancellationToken cancellationToken)
    {
        var source = await RateAsync(from, day, cancellationToken).ConfigureAwait(false);
        var target = await RateAsync(to, day, cancellationToken).ConfigureAwait(false);
        return source is > 0m && target is > 0m
            ? Math.Round(amount * target.Value / source.Value, 4, MidpointRounding.AwayFromZero)
            : throw MultiBranchErrors.ExchangeRateMissing(from, to, day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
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
