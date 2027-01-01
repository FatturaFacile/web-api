// <copyright file="SupplierMasterAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Deciding onboardings, overrides and the policy is reserved to compliance roles or an explicit grant.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The tenant of the request.</param>
public sealed class SupplierMasterAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] Roles = [TenantRoles.Owner, TenantRoles.Admin, "procurement_manager", "cfo", "compliance_officer"];

    /// <summary>Refuses a user who may not perform the action.</summary>
    /// <param name="action">decide, override or configure.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The action is refused.</exception>
    public async Task EnsureAsync(string action, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is { } userId && tenants.TenantId is { } tenantId)
        {
            string[] grants = [TenantRoles.Wildcard, "supplier-master.*", "supplier-master." + action];
            var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
            if (rows.Any(m => !m.IsSuspended && (Roles.Contains(m.Role, StringComparer.Ordinal) || m.Permissions.Any(p => grants.Contains(p, StringComparer.Ordinal)))))
            {
                return;
            }
        }

        throw new ForbiddenAccessException();
    }
}
