// <copyright file="SwissVatTaxpayer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Reads the identity of the taxpayer: the tenant of the request.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class SwissVatTaxpayer(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    /// <summary>
    /// Gives the UID-MWST of the taxpayer: the configured one, otherwise the UID or the VAT number of the tenant.
    /// </summary>
    /// <param name="settings">The Swiss VAT configuration.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The identifier, if any.</returns>
    public static string? Uid(SwissVatConfigValues settings, Tenant? tenant)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return new[] { settings.UidMwst, tenant?.UidNumber, tenant?.VatNumber }.FirstOrDefault(static v => !string.IsNullOrWhiteSpace(v));
    }

    /// <summary>
    /// Gives the company name of the taxpayer.
    /// </summary>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The legal name, otherwise the name, otherwise an empty text.</returns>
    public static string Name(Tenant? tenant) =>
        new[] { tenant?.LegalName, tenant?.Name }.FirstOrDefault(static v => !string.IsNullOrWhiteSpace(v)) ?? string.Empty;

    /// <summary>
    /// Finds the tenant of the request.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tenant, if any.</returns>
    public async Task<Tenant?> FindAsync(CancellationToken cancellationToken) =>
        tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
}
