// <copyright file="CostingApprovalAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ManufacturingCosting.Common;

/// <summary>Reserves the freeze and the archive of a standard cost version to owners, administrators, accountants and granted members.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="tenants">The tenant of the request.</param>
public sealed class CostingApprovalAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] Roles = [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant];

    private static readonly string[] Grants = ["manufacturing.costing.freeze", "manufacturing_costing.*", TenantRoles.Wildcard];

    /// <summary>Fails unless the user may freeze or archive versions.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The user may not.</exception>
    public async Task EnsureAllowedAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            throw new ForbiddenAccessException();
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        if (!rows.Any(m => !m.IsSuspended
            && (Roles.Contains(m.Role, StringComparer.Ordinal) || m.Permissions.Any(p => Grants.Contains(p, StringComparer.Ordinal)))))
        {
            throw new ForbiddenAccessException();
        }
    }
}
