// <copyright file="PlmApprovalAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Reserves approving and retiring documents to owners, administrators, production and technical staff.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The user.</param>
/// <param name="tenants">The company.</param>
public sealed class PlmApprovalAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] Roles = [TenantRoles.Owner, TenantRoles.Admin, "production", "technician"];

    private static readonly string[] Grants = ["plm.approve", "plm.*", TenantRoles.Wildcard];

    /// <summary>Fails unless the user may approve documents.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The user may not approve documents.</exception>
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
