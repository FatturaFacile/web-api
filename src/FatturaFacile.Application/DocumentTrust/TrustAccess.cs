// <copyright file="TrustAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Who may do what in the preservation archive: every writer proposes, owners and administrators decide and execute.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenant">The tenant.</param>
public sealed class TrustAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenant)
{
    private static readonly string[] ManagerRoles = [TenantRoles.Owner, TenantRoles.Admin];

    /// <summary>Gets the user who acts.</summary>
    /// <returns>The user.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">Nobody is signed in.</exception>
    public Guid RequireUser() => currentUser.UserId ?? throw TrustErrors.Forbidden();

    /// <summary>Requires the current user to be an owner or an administrator.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The user.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user is not a manager.</exception>
    public async Task<Guid> RequireManagerAsync(CancellationToken cancellationToken)
    {
        var userId = RequireUser();
        var tenantId = tenant.TenantId ?? Guid.Empty;
        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        var role = rows.FirstOrDefault(m => !m.IsSuspended)?.Role ?? string.Empty;
        return ManagerRoles.Contains(role, StringComparer.Ordinal) ? userId : throw TrustErrors.Forbidden();
    }
}
