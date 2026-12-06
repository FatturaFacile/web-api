// <copyright file="CreditManagerGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The "manageCredit" policy of the credit module: only the owner, an administrator, an accountant or a sales manager may
/// change credit limits, overrides, holds, allocations and provisions.
/// </summary>
/// <param name="memberships">The memberships of the tenants.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="tenants">The current tenant.</param>
public sealed class CreditManagerGuard(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    /// <summary>The role of the sales manager.</summary>
    public const string SalesManagerRole = "sales_manager";

    /// <summary>
    /// Gets the roles that manage the credit.
    /// </summary>
    public static IReadOnlyList<string> ManagerRoles { get; } = [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant, SalesManagerRole];

    /// <summary>
    /// Determines whether the signed-in user manages the credit of the tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the role of the user is one of <see cref="ManagerRoles"/>.</returns>
    public async Task<bool> IsManagerAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        var role = rows.Select(m => m.Role).FirstOrDefault();
        return role is not null && ManagerRoles.Contains(role, StringComparer.Ordinal);
    }

    /// <summary>
    /// Refuses the request with 403 unless the user manages the credit.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user is a credit manager.</returns>
    /// <exception cref="ForbiddenAccessException">The user does not manage the credit.</exception>
    public async Task EnsureManagerAsync(CancellationToken cancellationToken)
    {
        if (!await IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }
}
