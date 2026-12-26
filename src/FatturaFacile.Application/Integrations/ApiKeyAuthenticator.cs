// <copyright file="ApiKeyAuthenticator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Integrations;

/// <summary>
/// Authenticates an API key token and activates the tenant of the key: the key alone fixes the tenant, so nothing the
/// caller sends can select another one.
/// </summary>
/// <param name="allKeys">The keys of every tenant, to find the tenant by the token hash.</param>
/// <param name="keys">The keys of the active tenant.</param>
/// <param name="tenantRecords">The tenants.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class ApiKeyAuthenticator(
    ICrossTenantReader<ApiKey> allKeys,
    IRepository<ApiKey> keys,
    IRepository<Tenant> tenantRecords,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    TimeProvider time)
{
    private static readonly TimeSpan UsagePrecision = TimeSpan.FromMinutes(1);

    /// <summary>Authenticates a token.</summary>
    /// <param name="token">The token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The key, or null when the token is unknown, revoked or expired or the tenant is not active.</returns>
    public async Task<AuthenticatedApiKey?> AuthenticateAsync(string? token, CancellationToken cancellationToken)
    {
        if (!ApiKeyTokens.IsCandidate(token))
        {
            return null;
        }

        var hash = ApiKeyTokens.Hash(token!);
        var found = await allKeys.ListAsync(k => k.KeyHash == hash, cancellationToken).ConfigureAwait(false);
        var now = time.GetUtcNow().UtcDateTime;
        if (found.Count != 1 || !found[0].IsUsable(now) || found[0].TenantId is not { } tenantId)
        {
            return null;
        }

        var tenant = await tenantRecords.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        if (tenant is not { IsAccessible: true })
        {
            return null;
        }

        tenants.SetTenant(tenantId);
        if (found[0].LastUsedAt is not { } last || now - last >= UsagePrecision)
        {
            var key = await keys.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false);
            if (key is not null)
            {
                key.LastUsedAt = now;
                keys.Update(key);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        return new AuthenticatedApiKey(found[0].Id, tenantId, found[0].Scopes, tenant.IsMaintenance);
    }
}
