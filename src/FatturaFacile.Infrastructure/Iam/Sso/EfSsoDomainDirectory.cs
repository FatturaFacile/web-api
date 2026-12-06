// <copyright file="EfSsoDomainDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Iam.Sso;

/// <summary>
/// <see cref="ISsoDomainDirectory"/> over the provider tables, across tenants (the tenant filter is lifted on
/// purpose: the caller is an anonymous visitor). Only the public facts needed to start the flow are exposed.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class EfSsoDomainDirectory(ApplicationDbContext context) : ISsoDomainDirectory
{
    /// <inheritdoc/>
    public Task<SsoDiscoveryDto?> FindAsync(string domain, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(domain);
        return FindCoreAsync(domain, cancellationToken);
    }

    private async Task<SsoDiscoveryDto?> FindCoreAsync(string domain, CancellationToken cancellationToken)
    {
        var oidc = await context.SsoProviders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.Enabled && p.DeletedAt == null && p.TenantId != null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var match = oidc.Find(p => p.AllowedEmailDomains.Contains(domain, StringComparer.OrdinalIgnoreCase) && SsoProviderDto.IsReady(p, !string.IsNullOrEmpty(p.ClientSecretProtected)));
        if (match is not null)
        {
            return new SsoDiscoveryDto(match.TenantId!.Value, "oidc", match.Name);
        }

        var saml = await context.SamlProviders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.Enabled && p.DeletedAt == null && p.TenantId != null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var samlMatch = saml.Find(p => p.IdpCertificates.Count > 0 && p.AllowedEmailDomains.Contains(domain, StringComparer.OrdinalIgnoreCase));
        return samlMatch is null ? null : new SsoDiscoveryDto(samlMatch.TenantId!.Value, "saml", samlMatch.Name);
    }
}
