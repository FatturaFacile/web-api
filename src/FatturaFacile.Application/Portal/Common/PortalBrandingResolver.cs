// <copyright file="PortalBrandingResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Resolves a tenant's <see cref="PortalSetting"/> by request host (custom domain) or portal slug.
/// </summary>
/// <param name="crossTenantSettings">Cross-tenant reader for portal settings.</param>
/// <param name="tenants">Tenant repository.</param>
public sealed class PortalBrandingResolver(
    ICrossTenantReader<PortalSetting> crossTenantSettings,
    IRepository<Tenant> tenants)
{
    /// <summary>
    /// Resolves the portal setting matching the given host or slug.
    /// </summary>
    /// <param name="host">The request host name.</param>
    /// <param name="slug">The optional portal slug from query or header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching <see cref="PortalSetting"/>, or <see langword="null"/> when none matches.</returns>
    public async Task<PortalSetting?> ResolveAsync(string? host, string? slug, CancellationToken cancellationToken)
    {
        var normalizedHost = host?.Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(normalizedHost))
        {
            var byDomain = await crossTenantSettings.ListAsync(s => s.CustomDomain == normalizedHost, cancellationToken).ConfigureAwait(false);
            if (byDomain.Count > 0)
            {
                return byDomain[0];
            }
        }

        var normalizedSlug = slug?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(normalizedSlug))
        {
            return null;
        }

        var bySlug = await crossTenantSettings.ListAsync(s => s.PortalSlug == normalizedSlug, cancellationToken).ConfigureAwait(false);
        return bySlug.Count > 0 ? bySlug[0] : null;
    }

    /// <summary>
    /// Loads the owning tenant for a resolved <see cref="PortalSetting"/>.
    /// </summary>
    /// <param name="setting">The portal setting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The owning tenant, or <see langword="null"/>.</returns>
    public Task<Tenant?> ResolveTenantAsync(PortalSetting setting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return ResolveTenantCoreAsync(setting, cancellationToken);
    }

    private Task<Tenant?> ResolveTenantCoreAsync(PortalSetting setting, CancellationToken cancellationToken) =>
        setting.TenantId is { } tenantId
            ? tenants.GetByIdAsync(tenantId, cancellationToken)
            : Task.FromResult<Tenant?>(null);
}
