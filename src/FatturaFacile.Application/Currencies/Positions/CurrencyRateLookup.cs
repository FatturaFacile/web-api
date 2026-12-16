// <copyright file="CurrencyRateLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Currencies.Rates;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Currencies.Positions;

/// <summary>Finds the rate that converts a foreign currency into the functional one on a day.</summary>
/// <param name="selector">The rate selector.</param>
public sealed class CurrencyRateLookup(RateSelector selector)
{
    /// <summary>Gets the rate of a kind, or <see langword="null"/> when none applies (no rate is ever invented).</summary>
    /// <param name="currency">The foreign currency.</param>
    /// <param name="functional">The functional currency.</param>
    /// <param name="date">The day.</param>
    /// <param name="rateType">The kind of rate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The units of the functional currency for one unit of the currency, or <see langword="null"/>.</returns>
    public async Task<decimal?> TryAsync(string currency, string functional, DateOnly date, string rateType, CancellationToken cancellationToken)
    {
        try
        {
            var resolved = await selector.SelectAsync(currency, functional, date, rateType, contractReference: null, cancellationToken).ConfigureAwait(false);
            return decimal.Parse(resolved.Rate, CultureInfo.InvariantCulture);
        }
        catch (FieldRuleViolationException exception) when (string.Equals(exception.Code, CurrencyRateErrors.MissingCode, StringComparison.Ordinal))
        {
            return null;
        }
    }
}
