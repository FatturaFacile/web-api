// <copyright file="SdiChannelManagers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sdi.Common;

/// <summary>
/// The fiscal channel of a company is managed by its owners and administrators only.
/// </summary>
public static class SdiChannelManagers
{
    /// <summary>
    /// Reads the tracked active tenant after checking the role of the current user.
    /// </summary>
    /// <param name="tenants">The tenants.</param>
    /// <param name="memberships">The memberships.</param>
    /// <param name="tenantProvider">The tenant provider.</param>
    /// <param name="currentUser">The current user.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The tenant.</returns>
    /// <exception cref="ForbiddenAccessException">The user is neither owner nor administrator.</exception>
    /// <exception cref="EntityNotFoundException">The tenant does not exist.</exception>
    public static Task<Tenant> RequireTenantAsync(
        IRepository<Tenant> tenants,
        IRepository<TenantMembership> memberships,
        ITenantProvider tenantProvider,
        ICurrentUserService currentUser,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenants);
        ArgumentNullException.ThrowIfNull(memberships);
        ArgumentNullException.ThrowIfNull(tenantProvider);
        ArgumentNullException.ThrowIfNull(currentUser);
        return LoadAsync(tenants, memberships, tenantProvider.TenantId ?? Guid.Empty, currentUser.UserId ?? Guid.Empty, cancellationToken);
    }

    private static async Task<Tenant> LoadAsync(
        IRepository<Tenant> tenants,
        IRepository<TenantMembership> memberships,
        Guid tenantId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var own = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        return !own.Any(m => string.Equals(m.Role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(m.Role, TenantRoles.Admin, StringComparison.Ordinal))
            ? throw new ForbiddenAccessException()
            : await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(Tenant), tenantId);
    }
}
