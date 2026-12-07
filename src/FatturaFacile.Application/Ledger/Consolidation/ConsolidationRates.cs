// <copyright file="ConsolidationRates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;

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
