// <copyright file="DunningCompany.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>Gives the name the company signs its notices with.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class DunningCompany(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    /// <summary>Gets the legal name of the company, or its name when it has no legal name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The name; empty when no company is active.</returns>
    public async Task<string> NameAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return tenant is null ? string.Empty : Signature(tenant);
    }

    private static string Signature(Tenant tenant) => string.IsNullOrWhiteSpace(tenant.LegalName) ? tenant.Name : tenant.LegalName;
}
