// <copyright file="QuoteRoleGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The authorization rules of the CPQ routes (Laravel "QuotePolicy"): the quote belongs to the active tenant through the
/// tenant filter, so the rules left are the role of the user and the status of the quote.
/// </summary>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class QuoteRoleGate(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    /// <summary>
    /// Gets the roles that configure the approval tiers of the company.
    /// </summary>
    public static IReadOnlyList<string> TierManagerRoles { get; } = [TenantRoles.Owner, TenantRoles.Admin];

    /// <summary>
    /// Gets the roles that may decide an approval request.
    /// </summary>
    public static IReadOnlyList<string> ApproverRoles { get; } = [TenantRoles.Owner, TenantRoles.Admin, SalesManagerGuard.SalesManagerRole];

    /// <summary>
    /// Refuses the request when the quote can no longer be modified ("update": an accepted or invoiced quote is locked).
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <exception cref="ForbiddenAccessException">The quote is locked.</exception>
    public static void EnsureUpdatable(Quote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        if (QuoteStatus.IsLocked(quote.Status))
        {
            throw new ForbiddenAccessException();
        }
    }

    /// <summary>
    /// Refuses the request when the user may not configure the approval tiers ("manageApprovalTiers").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user is allowed.</returns>
    /// <exception cref="ForbiddenAccessException">The role of the user cannot configure the tiers.</exception>
    public async Task EnsureTierManagerAsync(CancellationToken cancellationToken)
    {
        var role = await CurrentRoleAsync(cancellationToken).ConfigureAwait(false);
        if (role is null || !TierManagerRoles.Contains(role, StringComparer.Ordinal))
        {
            throw new ForbiddenAccessException();
        }
    }

    /// <summary>
    /// Refuses the request when the user may not decide an approval request ("decideApproval").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The role of the user.</returns>
    /// <exception cref="ForbiddenAccessException">The role of the user cannot decide approvals.</exception>
    public async Task<string> EnsureApproverAsync(CancellationToken cancellationToken)
    {
        var role = await CurrentRoleAsync(cancellationToken).ConfigureAwait(false);
        return role is not null && ApproverRoles.Contains(role, StringComparer.Ordinal) ? role : throw new ForbiddenAccessException();
    }

    /// <summary>
    /// Gets the role of the current user in the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The role, or null when the user is not a member.</returns>
    public async Task<string?> CurrentRoleAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return null;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.Select(m => m.Role).FirstOrDefault();
    }
}
