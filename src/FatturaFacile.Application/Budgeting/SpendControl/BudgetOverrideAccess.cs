// <copyright file="BudgetOverrideAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Deciding an override is reserved to owners, administrators and members granted budgeting.override.approve.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The tenants.</param>
public sealed class BudgetOverrideAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] Roles = [TenantRoles.Owner, TenantRoles.Admin];
    private static readonly string[] Grants = ["*", "budgeting.*", "budgeting.override.approve"];

    /// <summary>Tells whether the current user may decide overrides.</summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>Whether the user may decide.</returns>
    public async Task<bool> CanDecideAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.Any(m => !m.IsSuspended && (Roles.Contains(m.Role, StringComparer.Ordinal) || m.Permissions.Any(p => Grants.Contains(p, StringComparer.Ordinal))));
    }

    /// <summary>Refuses a user who may not decide overrides.</summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The operation is refused.</exception>
    public async Task EnsureCanDecideAsync(CancellationToken cancellationToken)
    {
        if (!await CanDecideAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }
}
