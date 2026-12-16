// <copyright file="BudgetControlAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.Common;

/// <summary>Reserves settings and actual volumes to owners, administrators, accountants and members granted "budgeting.control.manage".</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The current tenant.</param>
public sealed class BudgetControlAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] Roles = [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant];

    private static readonly string[] Grants = ["*", "budgeting.*", "budgeting.control.manage"];

    /// <summary>Throws unless the user may manage the budget control.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The user may not.</exception>
    public async Task EnsureCanManageAsync(CancellationToken cancellationToken)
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
