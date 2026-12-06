// <copyright file="AccountingCurrency.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The accounting (functional) currency of the tenant and the rates into it (Laravel "TenantAccountingCurrency" and
/// "AccountingExchangeRate"): the currency every balance and report is read in.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="rates">The exchange rate resolver of the documents.</param>
public sealed class AccountingCurrency(IRepository<Tenant> tenants, ITenantProvider tenantProvider, InvoiceExchangeRateFreezer rates)
{
    /// <summary>
    /// The currency of a tenant that has none.
    /// </summary>
    public const string Fallback = "EUR";

    /// <summary>
    /// Reads the accounting currency of the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ISO 4217 code, "EUR" when the tenant has none.</returns>
    public async Task<string> CodeAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return string.IsNullOrWhiteSpace(tenant?.DefaultCurrency) ? Fallback : tenant.DefaultCurrency.ToUpperInvariant();
    }

    /// <summary>
    /// Reads the rate of a currency into the accounting currency on a date: the latest rate on or before it.
    /// </summary>
    /// <param name="currency">The currency.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounting-currency units per unit of the currency.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">No rate is known: none is assumed.</exception>
    public async Task<decimal> RateOnAsync(string currency, DateOnly date, CancellationToken cancellationToken) =>
        (await rates.ResolveAsync(currency, date, cancellationToken).ConfigureAwait(false)).Rate;
}
