// <copyright file="SalesManagerGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Documents;

/// <summary>
/// Reserves an action to the sales managers of the active tenant (Laravel "DiscountPolicyPolicy::manage" and
/// "SalesReturnPolicy::approve"): only the owner, admin and sales manager roles may manage discount policies and authorise
/// or refuse returns.
/// </summary>
/// <param name="memberships">The membership repository.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class SalesManagerGuard(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    /// <summary>
    /// The role of the sales managers.
    /// </summary>
    public const string SalesManagerRole = "sales_manager";

    /// <summary>
    /// Gets the roles of the active tenant that act as sales managers.
    /// </summary>
    public static IReadOnlyList<string> ManagerRoles { get; } = [TenantRoles.Owner, TenantRoles.Admin, SalesManagerRole];

    /// <summary>
    /// Determines whether the caller is a sales manager of the active tenant.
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
    /// Fails when the caller is not a sales manager of the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the caller is a sales manager.</returns>
    /// <exception cref="ForbiddenAccessException">The caller is not a sales manager.</exception>
    public async Task EnsureManagerAsync(CancellationToken cancellationToken)
    {
        if (!await IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }
}
