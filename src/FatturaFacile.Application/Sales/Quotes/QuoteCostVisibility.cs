// <copyright file="QuoteCostVisibility.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Decides whether the caller sees the industrial cost and the margin of a quote (Laravel "QuotePolicy::viewCost"): only
/// the owner, admin, sales manager and accountant roles of the active tenant do.
/// </summary>
/// <param name="memberships">The membership repository.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class QuoteCostVisibility(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    /// <summary>
    /// Gets the roles that see costs and margins.
    /// </summary>
    public static IReadOnlyList<string> CostVisibleRoles { get; } = [TenantRoles.Owner, TenantRoles.Admin, "sales_manager", TenantRoles.Accountant];

    /// <summary>
    /// Determines whether the caller may see the costs of the quotes of the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the role of the caller in the active tenant is cost-visible.</returns>
    public async Task<bool> CanViewCostAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        var role = rows.Select(m => m.Role).FirstOrDefault();
        return role is not null && CostVisibleRoles.Contains(role, StringComparer.Ordinal);
    }

    /// <summary>
    /// Refuses the request when the caller may not see the costs of the quotes (policy "viewCost").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the caller is allowed.</returns>
    /// <exception cref="ForbiddenAccessException">The role of the caller does not see costs.</exception>
    public async Task EnsureCanViewCostAsync(CancellationToken cancellationToken)
    {
        if (!await CanViewCostAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }
}
