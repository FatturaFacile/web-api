// <copyright file="LeaseAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LeaseAccounting.Common;

/// <summary>Reserves the operations that move the ledger to owners, administrators, accountants and members granted "leases.post".</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The current tenant.</param>
public sealed class LeaseAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] Roles = [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant];

    private static readonly string[] Grants = ["*", "leases.*", "leases.post"];

    /// <summary>Fails with a 403 unless the current user may post lease journals.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task of the check.</returns>
    /// <exception cref="ForbiddenAccessException">The user may not post.</exception>
    public async Task EnsureCanPostAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is { } userId && tenants.TenantId is { } tenantId)
        {
            var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
            if (rows.Any(m => !m.IsSuspended && (Roles.Contains(m.Role, StringComparer.Ordinal) || m.Permissions.Any(p => Grants.Contains(p, StringComparer.Ordinal)))))
            {
                return;
            }
        }

        throw new ForbiddenAccessException();
    }
}
