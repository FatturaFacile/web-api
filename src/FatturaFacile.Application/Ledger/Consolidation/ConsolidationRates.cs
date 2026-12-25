// <copyright file="ConsolidationRates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Finds the rate that translates one currency into another on a date, for the members and acquisitions that report in a currency other
/// than the group currency. The rates are the exchange rates of the active tenant (the owner of the group), crossed through its
/// accounting currency; a missing rate refuses the run, it is never invented.
/// </summary>
/// <param name="freezer">The exchange rate resolver of the active tenant.</param>
public sealed class ConsolidationRates(InvoiceExchangeRateFreezer freezer)
{
    /// <summary>
    /// Reads the rate of a currency into another on a date: the units of the target currency for one unit of the source.
    /// </summary>
    /// <param name="source">The source currency.</param>
    /// <param name="target">The target currency.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate with six decimals; 1 when the currencies are the same.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">No rate is available.</exception>
    public Task<decimal> RateAsync(string source, string target, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        return RateCoreAsync(source, target, date, cancellationToken);
    }

    /// <summary>
    /// Reads the rates that translate the figures of a member into the group currency. A rate the group fixed for the period end wins
    /// over the published ones: the closing rate, the average rate (else the mean of the closing rate and of the rate published at the
    /// start of the year) and the historical rate of the equity accounts (only when fixed).
    /// </summary>
    /// <param name="currency">The currency of the member.</param>
    /// <param name="groupCurrency">The currency of the group.</param>
    /// <param name="yearStart">The first day of the fiscal year.</param>
    /// <param name="periodEnd">The last day of the period.</param>
    /// <param name="fixedRates">The rates the group fixed for the period end, in the group currency.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rates with six decimals.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">A rate that is needed is neither fixed nor published.</exception>
    public Task<ConsolidationTranslationRates> TranslationAsync(string currency, string groupCurrency, DateOnly yearStart, DateOnly periodEnd, IReadOnlyList<IntercompanyPeriodRate> fixedRates, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(currency);
        ArgumentNullException.ThrowIfNull(groupCurrency);
        ArgumentNullException.ThrowIfNull(fixedRates);
        return TranslationCoreAsync(currency, groupCurrency, yearStart, periodEnd, fixedRates, cancellationToken);
    }

    private static decimal? Fixed(IReadOnlyList<IntercompanyPeriodRate> fixedRates, string currency, string type)
    {
        var row = fixedRates.FirstOrDefault(r => string.Equals(r.Currency, currency, StringComparison.OrdinalIgnoreCase) && string.Equals(r.RateType, type, StringComparison.Ordinal));
        return row is null ? null : ConsolidationNumbers.Rate(row.Rate);
    }

    private async Task<ConsolidationTranslationRates> TranslationCoreAsync(string currency, string groupCurrency, DateOnly yearStart, DateOnly periodEnd, IReadOnlyList<IntercompanyPeriodRate> fixedRates, CancellationToken cancellationToken)
    {
        if (string.Equals(currency, groupCurrency, StringComparison.OrdinalIgnoreCase))
        {
            return new ConsolidationTranslationRates(1m, 1m, Historical: null);
        }

        var fixedClosing = Fixed(fixedRates, currency, ConsolidationVocabulary.RateClosing);
        var closing = fixedClosing ?? await RateCoreAsync(currency, groupCurrency, periodEnd, cancellationToken).ConfigureAwait(false);
        var average = Fixed(fixedRates, currency, ConsolidationVocabulary.RateAverage);
        if (average is null)
        {
            decimal opening;
            try
            {
                opening = await RateCoreAsync(currency, groupCurrency, yearStart, cancellationToken).ConfigureAwait(false);
            }
            catch (BusinessRuleViolationException exception) when (fixedClosing is not null && string.Equals(exception.Code, InvoiceExchangeRateFreezer.MissingCode, StringComparison.Ordinal))
            {
                // With a fixed closing rate and no published rate at the start of the year, the closing rate stands for the average.
                opening = closing;
            }

            average = ConsolidationNumbers.Rate((closing + opening) / 2m);
        }

        return new ConsolidationTranslationRates(closing, average.Value, Fixed(fixedRates, currency, ConsolidationVocabulary.RateHistorical));
    }

    private async Task<decimal> RateCoreAsync(string source, string target, DateOnly date, CancellationToken cancellationToken)
    {
        if (string.Equals(source, target, StringComparison.OrdinalIgnoreCase))
        {
            return 1m;
        }

        var toAccounting = (await freezer.ResolveAsync(source, date, cancellationToken).ConfigureAwait(false)).Rate;
        var targetToAccounting = (await freezer.ResolveAsync(target, date, cancellationToken).ConfigureAwait(false)).Rate;
        return ConsolidationNumbers.Rate(toAccounting / targetToAccounting);
    }
}
