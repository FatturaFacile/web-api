// <copyright file="CollectionCompany.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollectionRemittances.Common;

/// <summary>The company of the request.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class CollectionCompany(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    /// <summary>Reads the country and the legal name of the company; the country is "IT" when unknown.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The country code and the legal name.</returns>
    public async Task<(string Country, string LegalName)> ReadAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var country = string.IsNullOrWhiteSpace(tenant?.Country) ? "IT" : tenant.Country.ToUpperInvariant();
        return (country, tenant?.LegalName ?? string.Empty);
    }

    /// <summary>Reads the VAT number, fiscal code or UID of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier, empty when unknown.</returns>
    public async Task<string> FiscalIdAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return new[] { tenant?.VatNumber, tenant?.FiscalCode, tenant?.UidNumber }.FirstOrDefault(v => !string.IsNullOrEmpty(v)) ?? string.Empty;
    }
}
