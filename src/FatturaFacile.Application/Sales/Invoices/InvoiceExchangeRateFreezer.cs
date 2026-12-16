// <copyright file="InvoiceExchangeRateFreezer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Freezes the exchange rate of a sales document at issue (Laravel "InvoiceExchangeRateResolver"). The rate is the units of the
/// accounting currency of the company (its default currency) for one unit of the document currency. A rate stated on the document
/// is kept; a document in the accounting currency takes one; any other takes the rate of the document date, or the latest earlier
/// one within five days, from the exchange rates of the company: direct, inverted or crossed through the euro. Without one the
/// document is refused with 422 "exchange_rate_missing": a rate is never invented. Once frozen the rate never changes.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="rates">The exchange rate repository.</param>
public sealed class InvoiceExchangeRateFreezer(IRepository<Tenant> tenants, ITenantProvider tenantProvider, IRepository<ExchangeRate> rates)
{
    /// <summary>
    /// The code of the refusal to issue a foreign currency document without a rate.
    /// </summary>
    public const string MissingCode = "exchange_rate_missing";

    /// <summary>
    /// The accounting currency of a company that cannot be found.
    /// </summary>
    public const string FallbackCurrency = "EUR";

    /// <summary>
    /// How many days before the document date the latest rate may be.
    /// </summary>
    public const int WindowDays = 5;

    private const string Euro = "EUR";

    /// <summary>
    /// Freezes the rate of an invoice that has none yet; a rate already stated or frozen is kept.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rate is set.</returns>
    /// <exception cref="BusinessRuleViolationException">The document is in a foreign currency and no rate is available.</exception>
    public Task FreezeAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return invoice.ExchangeRateSource is not null ? Task.CompletedTask : FreezeCoreAsync(invoice, cancellationToken);
    }

    /// <summary>
    /// Resolves the rate of a currency on a date.
    /// </summary>
    /// <param name="currency">The document currency.</param>
    /// <param name="date">The document date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate to freeze.</returns>
    /// <exception cref="BusinessRuleViolationException">No rate is available.</exception>
    public Task<FrozenRate> ResolveAsync(string currency, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        return ResolveCoreAsync(currency.Trim().ToUpperInvariant(), date, cancellationToken);
    }

    private static (decimal Rate, DateOnly Date)? Invert((decimal Rate, DateOnly Date)? found)
    {
        if (found is not { } value || value.Rate <= 0m)
        {
            return null;
        }

        var inverted = Math.Round(1m / value.Rate, ExchangeRate.RateDecimals, MidpointRounding.AwayFromZero);
        return inverted > 0m ? (inverted, value.Date) : null;
    }

    private async Task FreezeCoreAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        var frozen = await ResolveCoreAsync(invoice.Currency, invoice.Date, cancellationToken).ConfigureAwait(false);
        invoice.FreezeExchangeRate(frozen.Rate, frozen.Source, frozen.Date);
    }

    private async Task<FrozenRate> ResolveCoreAsync(string currency, DateOnly date, CancellationToken cancellationToken)
    {
        var accounting = await AccountingCurrencyAsync(cancellationToken).ConfigureAwait(false);
        if (string.Equals(currency, accounting, StringComparison.Ordinal))
        {
            return new FrozenRate(1m, InvoiceExchangeRateSources.AccountingCurrency, date);
        }

        var found = await FindAsync(currency, accounting, date, cancellationToken).ConfigureAwait(false)
            ?? await CrossAsync(currency, accounting, date, cancellationToken).ConfigureAwait(false);
        return found is { } rate
            ? new FrozenRate(rate.Rate, InvoiceExchangeRateSources.Service, rate.Date)
            : throw new BusinessRuleViolationException(
                MissingCode,
                $"No {currency}/{accounting} exchange rate on or before {date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}: state the rate or synchronise the exchange rates.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["currency"] = currency, ["accounting_currency"] = accounting, ["base"] = currency, ["quote"] = accounting, ["date"] = date });
    }

    private async Task<string> AccountingCurrencyAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return tenant?.DefaultCurrency ?? FallbackCurrency;
    }

    private async Task<(decimal Rate, DateOnly Date)?> FindAsync(string from, string to, DateOnly date, CancellationToken cancellationToken)
    {
        var direct = await LatestAsync(from, to, date, cancellationToken).ConfigureAwait(false);
        return direct ?? Invert(await LatestAsync(to, from, date, cancellationToken).ConfigureAwait(false));
    }

    private async Task<(decimal Rate, DateOnly Date)?> CrossAsync(string from, string to, DateOnly date, CancellationToken cancellationToken)
    {
        var first = await FindAsync(from, Euro, date, cancellationToken).ConfigureAwait(false);
        var second = first is null ? null : await FindAsync(Euro, to, date, cancellationToken).ConfigureAwait(false);
        if (first is not { } left || second is not { } right)
        {
            return null;
        }

        var crossed = Math.Round(left.Rate * right.Rate, ExchangeRate.RateDecimals, MidpointRounding.AwayFromZero);
        if (crossed <= 0m)
        {
            return null;
        }

        var older = left.Date < right.Date ? left.Date : right.Date;
        return (crossed, older);
    }

    private async Task<(decimal Rate, DateOnly Date)?> LatestAsync(string source, string target, DateOnly date, CancellationToken cancellationToken)
    {
        var floor = date.AddDays(-WindowDays);
        var candidates = (await rates.ListAsync(r => r.Source == source && r.Target == target && r.EffectiveDate <= date && r.EffectiveDate >= floor, cancellationToken).ConfigureAwait(false)).Where(r => r.IsReferenceRate).ToList();
        var latest = candidates.OrderByDescending(r => r.EffectiveDate).ThenByDescending(r => r.Version).FirstOrDefault();
        return latest is null ? null : (latest.Rate, latest.EffectiveDate);
    }
}
