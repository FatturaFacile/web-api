// <copyright file="OmniTenantCountry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Reads the country of the active company.</summary>
/// <param name="companies">The companies.</param>
/// <param name="tenant">The active tenant.</param>
public sealed class OmniTenantCountry(IRepository<Tenant> companies, ITenantProvider tenant)
{
    private const string Default = "CH";

    /// <summary>Gets the country.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ISO code, "CH" when unknown.</returns>
    public async Task<string> GetAsync(CancellationToken cancellationToken)
    {
        var company = tenant.TenantId is { } id ? await companies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return company?.Country is { Length: > 0 } country ? country : Default;
    }
}
