// <copyright file="ManufacturingApprovalAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.Common;

/// <summary>Restricts the release of engineering data to the manufacturing managers.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The user.</param>
/// <param name="tenants">The tenant.</param>
public sealed class ManufacturingApprovalAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] Roles = [TenantRoles.Owner, TenantRoles.Admin, "production"];

    private static readonly string[] Grants = ["manufacturing.approve", "manufacturing.*", TenantRoles.Wildcard];

    /// <summary>Fails unless the user manages manufacturing.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The user does not manage manufacturing.</exception>
    public Task EnsureAllowedAsync(CancellationToken cancellationToken) => EnsureAsync(Roles, Grants, cancellationToken);

    /// <summary>Fails unless the user owns or administers the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The user is neither owner nor administrator.</exception>
    public Task EnsureAdministratorAsync(CancellationToken cancellationToken) =>
        EnsureAsync([TenantRoles.Owner, TenantRoles.Admin], [TenantRoles.Wildcard], cancellationToken);

    private async Task EnsureAsync(string[] roles, string[] grants, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            throw new ForbiddenAccessException();
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        if (!rows.Any(m => !m.IsSuspended
            && (roles.Contains(m.Role, StringComparer.Ordinal) || m.Permissions.Any(p => grants.Contains(p, StringComparer.Ordinal)))))
        {
            throw new ForbiddenAccessException();
        }
    }
}
