// <copyright file="MultiBranchJurisdiction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The fiscal jurisdiction of the tenant: Swiss for CH and LI, Italian otherwise.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class MultiBranchJurisdiction(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    /// <summary>Tells whether the tenant is Swiss.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> for CH and LI.</returns>
    public async Task<bool> IsSwissAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return string.Equals(tenant?.Country, "CH", StringComparison.Ordinal) || string.Equals(tenant?.Country, "LI", StringComparison.Ordinal);
    }
}
