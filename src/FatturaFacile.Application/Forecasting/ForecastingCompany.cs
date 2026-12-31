// <copyright file="ForecastingCompany.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Reads the company of the active tenant: its country, currency and forecasting settings.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class ForecastingCompany(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    private const string Fallback = "EUR";

    /// <summary>Gets the currency of a company.</summary>
    /// <param name="tenant">The company.</param>
    /// <returns>The ISO 4217 code, "EUR" when there is none.</returns>
    public static string Currency(Tenant? tenant) =>
        string.IsNullOrWhiteSpace(tenant?.DefaultCurrency) ? Fallback : tenant.DefaultCurrency.ToUpperInvariant();

    /// <summary>Reads the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company, if a tenant is active.</returns>
    public async Task<Tenant?> CurrentAsync(CancellationToken cancellationToken) =>
        tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
}
