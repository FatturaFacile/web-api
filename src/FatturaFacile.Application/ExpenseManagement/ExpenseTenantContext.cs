// <copyright file="ExpenseTenantContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The country-driven defaults of the company: its fiscal jurisdiction and its base currency.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenant">The current tenant.</param>
public sealed class ExpenseTenantContext(IRepository<Tenant> tenants, ITenantProvider tenant)
{
    /// <summary>Gets the fiscal jurisdiction of the company (Switzerland for a Swiss company, Italy otherwise).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The jurisdiction.</returns>
    public async Task<string> JurisdictionAsync(CancellationToken cancellationToken) =>
        ExpenseJurisdictions.OfCountry((await CurrentAsync(cancellationToken).ConfigureAwait(false))?.Country);

    /// <summary>Gets the base currency of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The currency, EUR when the company is unknown.</returns>
    public async Task<string> BaseCurrencyAsync(CancellationToken cancellationToken) =>
        (await CurrentAsync(cancellationToken).ConfigureAwait(false))?.DefaultCurrency ?? "EUR";

    private async Task<Tenant?> CurrentAsync(CancellationToken cancellationToken) =>
        tenant.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
}
