// <copyright file="SupplierPortalAuthStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The repositories of the anonymous sign-in, including the two lookups that run before a tenant is known.</summary>
/// <param name="AnyUsers">Portal users of every tenant.</param>
/// <param name="AnyLinks">Links of every tenant.</param>
/// <param name="Users">The portal users.</param>
/// <param name="Links">The links.</param>
/// <param name="Suppliers">The suppliers.</param>
/// <param name="Tokens">The tokens.</param>
/// <param name="Logs">The activity log.</param>
/// <param name="Companies">The tenants.</param>
public sealed record SupplierPortalAuthStore(
    ICrossTenantReader<SupplierPortalUser> AnyUsers,
    ICrossTenantReader<SupplierMagicLink> AnyLinks,
    IRepository<SupplierPortalUser> Users,
    IRepository<SupplierMagicLink> Links,
    IRepository<Supplier> Suppliers,
    IRepository<PortalAccessToken> Tokens,
    IRepository<SupplierActivityLog> Logs,
    IRepository<Tenant> Companies)
{
    /// <summary>The usable accounts of an address.</summary>
    /// <param name="normalizedEmail">The normalized address.</param>
    /// <param name="tenantId">The company, when known.</param>
    /// <param name="limit">The most accounts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts.</returns>
    public async Task<IReadOnlyList<SupplierPortalUser>> AccountsAsync(string normalizedEmail, Guid? tenantId, int limit, CancellationToken cancellationToken)
    {
        var found = await AnyUsers.ListAsync(u => u.NormalizedEmail == normalizedEmail && u.Status != SupplierPortalVocabulary.UserSuspended, cancellationToken).ConfigureAwait(false);
        return [.. found.Where(u => u.TenantId is not null && (tenantId is null || u.TenantId == tenantId)).Take(limit)];
    }

    /// <summary>Finds a link by the hash of its token.</summary>
    /// <param name="hash">The hash.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link.</returns>
    public async Task<SupplierMagicLink?> FindLinkAsync(string hash, CancellationToken cancellationToken)
    {
        var found = await AnyLinks.ListAsync(l => l.TokenHash == hash, cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? found[0] : null;
    }
}
