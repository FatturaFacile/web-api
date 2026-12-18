// <copyright file="LedgerRates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Converts the amounts of the cost ledger into the currency of the company.</summary>
/// <param name="tenants">The company.</param>
/// <param name="tenantProvider">The current company.</param>
/// <param name="rates">The exchange rates.</param>
public sealed class LedgerRates(IRepository<Tenant> tenants, ITenantProvider tenantProvider, IRepository<ExchangeRate> rates)
{
    /// <summary>Gives the currency of the company.</summary>
    /// <param name="fallback">The currency to use when the company has none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The currency code.</returns>
    public async Task<string> BaseCurrencyAsync(string fallback, CancellationToken cancellationToken)
    {
        var company = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return company?.DefaultCurrency ?? fallback;
    }

    /// <summary>Gives the country of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The country code, or an empty text.</returns>
    public async Task<string> CountryAsync(CancellationToken cancellationToken)
    {
        var company = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return company?.Country ?? string.Empty;
    }

    /// <summary>Gives the company currency per unit of a currency on a day, as the latest reference rate (direct or inverse); 1 while none is known.</summary>
    /// <param name="from">The currency of the document.</param>
    /// <param name="to">The currency of the company.</param>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate.</returns>
    public async Task<decimal> RateAsync(string from, string to, DateOnly date, CancellationToken cancellationToken)
    {
        if (string.Equals(from, to, StringComparison.Ordinal))
        {
            return 1m;
        }

        var direct = await LatestAsync(from, to, date, cancellationToken).ConfigureAwait(false);
        var inverse = direct is null ? await LatestAsync(to, from, date, cancellationToken).ConfigureAwait(false) : null;
        var rate = direct ?? (inverse is { } opposite ? 1m / opposite : 1m);
        return Math.Round(rate, 8, MidpointRounding.AwayFromZero);
    }

    private async Task<decimal?> LatestAsync(string source, string target, DateOnly date, CancellationToken cancellationToken)
    {
        var found = await rates.ListAsync(r => r.Source == source && r.Target == target && r.Rate > 0m && r.EffectiveDate <= date, cancellationToken).ConfigureAwait(false);
        return found.Where(r => r.IsReferenceRate).OrderByDescending(r => r.EffectiveDate).Select(r => (decimal?)r.Rate).FirstOrDefault();
    }
}
