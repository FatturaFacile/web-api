// <copyright file="InventoryManagerAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// Tells whether the current user is an inventory manager (the legacy gate "inventory.manage" and "InventoryManagers": the
/// owner or an admin of the active tenant).
/// </summary>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class InventoryManagerAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] ManagerRoles = [TenantRoles.Owner, TenantRoles.Admin];

    /// <summary>
    /// Gets the current user, which the handlers record as the author of a change.
    /// </summary>
    public Guid? UserId => currentUser.UserId;

    /// <summary>
    /// Tells whether the current user is an owner or admin of the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> for a manager.</returns>
    public async Task<bool> IsManagerAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.Any(m => !m.IsSuspended && ManagerRoles.Contains(m.Role, StringComparer.Ordinal));
    }

    /// <summary>
    /// Fails with a 403 unless the current user is a manager.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user is a manager.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The user is not a manager.</exception>
    public async Task EnsureAsync(CancellationToken cancellationToken)
    {
        if (!await IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.NotManager();
        }
    }
}
