// <copyright file="ConsolidationTenantDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Looks up the companies (tenants) a consolidation group can contain: the active tenant itself and the tenants the signed-in user belongs
/// to. A group never reveals the name of a tenant the user has no access to.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class ConsolidationTenantDirectory(
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    ICurrentUserService currentUser,
    ITenantProvider tenantProvider)
{
    /// <summary>
    /// Gets the active tenant, which is the parent company of the groups it owns.
    /// </summary>
    public Guid? ActiveTenantId => tenantProvider.TenantId;

    /// <summary>
    /// Tells whether a tenant exists and the signed-in user may put it in a group: it is the active tenant or one the user belongs to.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the tenant can be a member.</returns>
    public async Task<bool> IsAccessibleAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        return await tenants.AnyAsync(t => t.Id == tenantId, cancellationToken).ConfigureAwait(false)
            && (tenantProvider.TenantId == tenantId || await IsMemberOfAsync(tenantId, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Reads the names of tenants.
    /// </summary>
    /// <param name="tenantIds">The tenants.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The name of each tenant that exists, by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IReadOnlyCollection<Guid> tenantIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenantIds);
        return NamesCoreAsync(tenantIds, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, string>> NamesCoreAsync(IReadOnlyCollection<Guid> tenantIds, CancellationToken cancellationToken)
    {
        if (tenantIds.Count == 0)
        {
            return new Dictionary<Guid, string>();
        }

        var rows = await tenants.ListAsync(t => tenantIds.Contains(t.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(t => t.Id, t => t.Name);
    }

    private async Task<bool> IsMemberOfAsync(Guid tenantId, CancellationToken cancellationToken) =>
        currentUser.UserId is { } userId
        && await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
}
