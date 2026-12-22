// <copyright file="SelfInvoiceFx.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Currencies.Rates;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Finds the rate that converts the amounts of a supplier invoice to euro (Laravel "resolveExchangeRate").</summary>
/// <param name="selector">The selector of the exchange rates.</param>
public sealed class SelfInvoiceFx(RateSelector selector)
{
    private const string Euro = "EUR";
    private const string Manual = "manual";
    private const string Ecb = "ECB";

    /// <summary>Resolves the rate: none for the euro, the manual one when given, the stored one otherwise.</summary>
    /// <param name="currency">The currency of the supplier invoice.</param>
    /// <param name="date">The day.</param>
    /// <param name="manualRate">The rate chosen by the user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">No rate applies.</exception>
    public Task<SelfInvoiceRate> ResolveAsync(string currency, DateOnly date, decimal? manualRate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(currency);
        return ResolveCoreAsync(currency.Trim().ToUpperInvariant(), date, manualRate, cancellationToken);
    }

    private async Task<SelfInvoiceRate> ResolveCoreAsync(string currency, DateOnly date, decimal? manualRate, CancellationToken cancellationToken)
    {
        if (string.Equals(currency, Euro, StringComparison.Ordinal))
        {
            return new SelfInvoiceRate(1m, date, Euro);
        }

        if (manualRate is > 0m)
        {
            return new SelfInvoiceRate(manualRate.Value, date, Manual);
        }

        try
        {
            var resolved = await selector.SelectAsync(currency, Euro, date, ExchangeRateTypes.Mid, contractReference: null, cancellationToken).ConfigureAwait(false);
            return new SelfInvoiceRate(decimal.Parse(resolved.Rate, NumberStyles.Number, CultureInfo.InvariantCulture), resolved.ValidOn, Ecb);
        }
        catch (FieldRuleViolationException missing) when (string.Equals(missing.Code, CurrencyRateErrors.MissingCode, StringComparison.Ordinal))
        {
            throw EsterometroErrors.FxRateUnavailable(currency, date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }
    }
}
