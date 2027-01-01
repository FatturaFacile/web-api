// <copyright file="CurrencyReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The currency reader.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class CurrencyReader(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    /// <summary>Runs the read async operation.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<string> ReadAsync(CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        return string.IsNullOrWhiteSpace(tenant?.DefaultCurrency) ? "EUR" : tenant.DefaultCurrency;
    }
}
