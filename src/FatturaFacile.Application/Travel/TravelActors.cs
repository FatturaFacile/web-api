// <copyright file="TravelActors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;

namespace FatturaFacile.Application.Travel;

/// <summary>
/// Who may do what in travel expense. Every member requests and follows the own trips and reads the rate tables. Owners,
/// administrators, HR and accountants (or members granted travel.manage) see every trip; the rate tables are maintained by the
/// same roles or by members granted travel.rates.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenant">The tenant.</param>
public sealed class TravelActors(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenant)
{
    private static readonly string[] ManagerRoles = [TenantRoles.Owner, TenantRoles.Admin, "hr", TenantRoles.Accountant];
    private static readonly string[] ManagerGrants = [TenantRoles.Wildcard, "travel.manage", "travel.*"];
    private static readonly string[] RateGrants = [TenantRoles.Wildcard, "travel.rates", "travel.*"];
    private static readonly string[] ApproverGrants = [TenantRoles.Wildcard, "travel.approve", "travel.*"];
    private static readonly string[] FinanceRoles = [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant];
    private static readonly string[] FinanceGrants = [TenantRoles.Wildcard, "travel.reconcile", "travel.*"];

    private TenantMembership? _membership;
    private bool _loaded;

    /// <summary>Gets the current user.</summary>
    /// <returns>The identifier of the user.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">Nobody is signed in.</exception>
    public Guid RequireUserId() => currentUser.UserId ?? throw TravelErrors.Forbidden();

    /// <summary>Requires the current user to be an active member of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user is not an active member.</exception>
    public async Task EnsureMemberAsync(CancellationToken cancellationToken)
    {
        _ = RequireUserId();
        if (await CurrentMembershipAsync(cancellationToken).ConfigureAwait(false) is null)
        {
            throw TravelErrors.Forbidden();
        }
    }

    /// <summary>Tells whether the current user sees and manages every trip of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for a manager.</returns>
    public async Task<bool> IsManagerAsync(CancellationToken cancellationToken)
    {
        var membership = await CurrentMembershipAsync(cancellationToken).ConfigureAwait(false);
        return membership is not null && HasRoleOrGrant(membership, ManagerRoles, ManagerGrants);
    }

    /// <summary>
    /// Tells whether the current user approves a trip: owners, administrators, HR and accountants (or members granted
    /// travel.approve) approve, but never their own trip, except for the owner of the company.
    /// </summary>
    /// <param name="trip">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the user may approve or reject the trip.</returns>
    public Task<bool> CanApproveAsync(TravelTrip trip, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(trip);
        return CanApproveCoreAsync(trip, cancellationToken);
    }

    /// <summary>Tells whether the current user settles advances and reconciles trips (owner, administrator, accountant or travel.reconcile).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for a finance user.</returns>
    public async Task<bool> CanSettleAsync(CancellationToken cancellationToken)
    {
        var membership = await CurrentMembershipAsync(cancellationToken).ConfigureAwait(false);
        return membership is not null && HasRoleOrGrant(membership, FinanceRoles, FinanceGrants);
    }

    /// <summary>Requires the current user to maintain the rate tables.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user may not maintain the rate tables.</exception>
    public async Task EnsureRateMaintainerAsync(CancellationToken cancellationToken)
    {
        var membership = await CurrentMembershipAsync(cancellationToken).ConfigureAwait(false);
        if (membership is null || !HasRoleOrGrant(membership, ManagerRoles, RateGrants))
        {
            throw TravelErrors.Forbidden();
        }
    }

    /// <summary>Tells whether a user is an active member of the company.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for a member.</returns>
    public async Task<bool> IsMemberAsync(Guid userId, CancellationToken cancellationToken) =>
        await MembershipAsync(userId, cancellationToken).ConfigureAwait(false) is not null;

    private static bool HasRoleOrGrant(TenantMembership membership, string[] roles, string[] grants) =>
        roles.Contains(membership.Role, StringComparer.Ordinal) || membership.Permissions.Any(p => grants.Contains(p, StringComparer.Ordinal));

    private async Task<bool> CanApproveCoreAsync(TravelTrip trip, CancellationToken cancellationToken)
    {
        var membership = await CurrentMembershipAsync(cancellationToken).ConfigureAwait(false);
        return membership is not null
            && HasRoleOrGrant(membership, ManagerRoles, ApproverGrants)
            && (trip.UserId != currentUser.UserId || string.Equals(membership.Role, TenantRoles.Owner, StringComparison.Ordinal));
    }

    private async Task<TenantMembership?> CurrentMembershipAsync(CancellationToken cancellationToken)
    {
        if (!_loaded)
        {
            _membership = currentUser.UserId is { } userId ? await MembershipAsync(userId, cancellationToken).ConfigureAwait(false) : null;
            _loaded = true;
        }

        return _membership;
    }

    private async Task<TenantMembership?> MembershipAsync(Guid userId, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? Guid.Empty;
        return (await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(m => !m.IsSuspended);
    }
}
