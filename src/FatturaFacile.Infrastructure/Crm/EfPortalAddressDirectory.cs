// <copyright file="EfPortalAddressDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Portal;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Crm;

/// <summary>
/// <see cref="IPortalAddressDirectory"/> over "portal_settings": the tenant filter is bypassed because the slugs and
/// the domains are unique across tenants.
/// </summary>
/// <param name="context">The context.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class EfPortalAddressDirectory(ApplicationDbContext context, ITenantProvider tenants) : IPortalAddressDirectory
{
    /// <inheritdoc/>
    public Task<bool> IsSlugTakenAsync(string slug, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(slug);
        var tenant = tenants.TenantId;
        return context.PortalSettings
            .IgnoreQueryFilters([QueryFilterNames.Tenant])
            .AnyAsync(s => s.PortalSlug == slug && s.TenantId != tenant, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> IsDomainTakenAsync(string domain, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(domain);
        var tenant = tenants.TenantId;
        return context.PortalSettings
            .IgnoreQueryFilters([QueryFilterNames.Tenant])
            .AnyAsync(s => s.CustomDomain == domain && s.TenantId != tenant, cancellationToken);
    }
}
