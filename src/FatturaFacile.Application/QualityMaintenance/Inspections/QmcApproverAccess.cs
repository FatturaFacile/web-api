// <copyright file="QmcApproverAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Reserves the sign-off decisions to owners, administrators and members granted "quality_maintenance.approve".</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The current tenant.</param>
public sealed class QmcApproverAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] Roles = [TenantRoles.Owner, TenantRoles.Admin];

    private static readonly string[] Grants = ["*", "quality_maintenance.*", "quality_maintenance.approve"];

    /// <summary>Fails with a 403 unless the current user may approve.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The user may not approve.</exception>
    public async Task EnsureCanApproveAsync(CancellationToken cancellationToken)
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
