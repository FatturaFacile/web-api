// <copyright file="AllocationRunAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>
/// Tells whether the current user posts and reverses allocation runs (the Laravel policy ability "runAllocations"): owners,
/// administrators and accountants, and the members granted "controlling.allocations.run", "controlling.*" or "*".
/// </summary>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class AllocationRunAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    /// <summary>The permission that allows the runs.</summary>
    public const string RunPermission = "controlling.allocations.run";

    private const string ModuleWildcard = "controlling.*";

    private static readonly string[] RunnerRoles = [TenantRoles.Owner, TenantRoles.Admin, "accountant"];

    private static readonly string[] Grants = [RunPermission, ModuleWildcard, TenantRoles.Wildcard];

    /// <summary>Fails with a 403 unless the current user posts and reverses allocation runs.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user may run allocations.</returns>
    /// <exception cref="ForbiddenAccessException">The user may not run allocations.</exception>
    public async Task EnsureAllowedAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            throw new ForbiddenAccessException();
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        if (!rows.Any(m => !m.IsSuspended
            && (RunnerRoles.Contains(m.Role, StringComparer.Ordinal) || m.Permissions.Any(p => Grants.Contains(p, StringComparer.Ordinal)))))
        {
            throw new ForbiddenAccessException();
        }
    }
}
