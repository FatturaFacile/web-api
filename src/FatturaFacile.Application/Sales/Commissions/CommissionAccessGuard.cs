// <copyright file="CommissionAccessGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Reserves the management of commissions and targets to the managers of the active tenant (Laravel
/// "SalesCommissionPolicy::manage"): the owner, admin, accountant and sales manager roles. The other members only read the
/// statements and targets of their own sales representative.
/// </summary>
/// <param name="memberships">The membership repository.</param>
/// <param name="representatives">The sales representatives.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class CommissionAccessGuard(
    IRepository<TenantMembership> memberships,
    IRepository<SalesRepresentative> representatives,
    ICurrentUserService currentUser,
    ITenantProvider tenants)
{
    /// <summary>
    /// Gets the roles of the active tenant that manage commissions.
    /// </summary>
    public static IReadOnlyList<string> ManagerRoles { get; } = [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant, SalesManagerGuard.SalesManagerRole];

    /// <summary>
    /// Determines whether the caller manages the commissions of the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the role of the caller in the active tenant is a manager role.</returns>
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
    /// Fails when the caller does not manage the commissions of the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the caller is a manager.</returns>
    /// <exception cref="ForbiddenAccessException">The caller is not a manager.</exception>
    public async Task EnsureManagerAsync(CancellationToken cancellationToken)
    {
        if (!await IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }

    /// <summary>
    /// Finds the sales representative linked to the caller.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representative, or <see langword="null"/> when the caller is not linked to one.</returns>
    public async Task<SalesRepresentative?> FindOwnRepresentativeAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
        {
            return null;
        }

        var rows = await representatives.ListAsync(r => r.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.FirstOrDefault();
    }
}
