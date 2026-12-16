// <copyright file="BudgetApprovalAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>
/// Tells whether the current user approves and locks budgets (the Laravel policy ability "approve"): owners and administrators,
/// and the members granted "budgeting.approve", "budgeting.*" or "*".
/// </summary>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class BudgetApprovalAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] ApproverRoles = [TenantRoles.Owner, TenantRoles.Admin];

    private static readonly string[] Grants = ["budgeting.approve", "budgeting.*", TenantRoles.Wildcard];

    /// <summary>Fails with a 403 unless the current user approves budgets.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user may approve.</returns>
    /// <exception cref="ForbiddenAccessException">The user may not approve budgets.</exception>
    public async Task EnsureAllowedAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            throw new ForbiddenAccessException();
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        if (!rows.Any(m => !m.IsSuspended
            && (ApproverRoles.Contains(m.Role, StringComparer.Ordinal) || m.Permissions.Any(p => Grants.Contains(p, StringComparer.Ordinal)))))
        {
            throw new ForbiddenAccessException();
        }
    }
}
