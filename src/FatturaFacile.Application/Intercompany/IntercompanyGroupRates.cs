// <copyright file="IntercompanyGroupRates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Converts amounts into the group currency with the exchange rates of the owner of the group.
/// </summary>
/// <param name="rates">The exchange rates.</param>
public sealed class IntercompanyGroupRates(ConsolidationRates rates)
{
    private readonly Dictionary<(string From, string To, DateOnly Date), decimal> _known = [];

    /// <summary>Converts an amount.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="from">Its currency.</param>
    /// <param name="to">The group currency.</param>
    /// <param name="date">The date of the rate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amount with four decimals.</returns>
    /// <exception cref="BusinessRuleViolationException">No rate is published.</exception>
    public Task<decimal> ConvertAsync(decimal amount, string from, string to, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        return ConvertCoreAsync(amount, from, to, date, cancellationToken);
    }

    private async Task<decimal> ConvertCoreAsync(decimal amount, string from, string to, DateOnly date, CancellationToken cancellationToken)
    {
        var key = (from.ToUpperInvariant(), to.ToUpperInvariant(), date);
        if (!_known.TryGetValue(key, out var rate))
        {
            try
            {
                rate = await rates.RateAsync(key.Item1, key.Item2, date, cancellationToken).ConfigureAwait(false);
            }
            catch (BusinessRuleViolationException exception) when (string.Equals(exception.Code, InvoiceExchangeRateFreezer.MissingCode, StringComparison.Ordinal))
            {
                throw IntercompanyErrors.RateMissing(exception.Message);
            }

            _known[key] = rate;
        }

        return Math.Round(amount * rate, 4, MidpointRounding.AwayFromZero);
    }
}
