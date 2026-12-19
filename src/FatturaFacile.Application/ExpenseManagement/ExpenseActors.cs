// <copyright file="ExpenseActors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>
/// Who may do what in expense management. Every member claims the own expenses. Owners, administrators, HR and accountants (or
/// members granted expense_management.manage) see every report and the corporate cards; owners, administrators and accountants
/// (or members granted expense_management.settle) reconcile the cards and settle the reports.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenant">The tenant.</param>
public sealed class ExpenseActors(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenant)
{
    private static readonly string[] ManagerRoles = [TenantRoles.Owner, TenantRoles.Admin, "hr", TenantRoles.Accountant];
    private static readonly string[] ManagerGrants = [TenantRoles.Wildcard, "expense_management.manage", "expense_management.*"];
    private static readonly string[] FinanceRoles = [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant];
    private static readonly string[] FinanceGrants = [TenantRoles.Wildcard, "expense_management.settle", "expense_management.*"];

    private TenantMembership? _membership;
    private bool _loaded;

    /// <summary>Gets the current user.</summary>
    /// <returns>The identifier of the user.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">Nobody is signed in.</exception>
    public Guid RequireUserId() => currentUser.UserId ?? throw ExpenseErrors.Forbidden();

    /// <summary>Loads who the current user is in expense management; fails unless the user is an active member of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The viewer.</returns>
    public async Task<ExpenseViewer> ViewerAsync(CancellationToken cancellationToken)
    {
        await EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        return new ExpenseViewer(
            RequireUserId(),
            await IsManagerAsync(cancellationToken).ConfigureAwait(false),
            await IsFinanceAsync(cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Requires the current user to be an active member of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user is not an active member.</exception>
    public async Task EnsureMemberAsync(CancellationToken cancellationToken)
    {
        _ = RequireUserId();
        if (await CurrentMembershipAsync(cancellationToken).ConfigureAwait(false) is null)
        {
            throw ExpenseErrors.Forbidden();
        }
    }

    /// <summary>Tells whether the current user sees every report of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for a manager.</returns>
    public async Task<bool> IsManagerAsync(CancellationToken cancellationToken)
    {
        var membership = await CurrentMembershipAsync(cancellationToken).ConfigureAwait(false);
        return membership is not null && HasRoleOrGrant(membership, ManagerRoles, ManagerGrants);
    }

    /// <summary>Tells whether the current user settles reports and reconciles the corporate cards.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for a finance user.</returns>
    public async Task<bool> IsFinanceAsync(CancellationToken cancellationToken)
    {
        var membership = await CurrentMembershipAsync(cancellationToken).ConfigureAwait(false);
        return membership is not null && HasRoleOrGrant(membership, FinanceRoles, FinanceGrants);
    }

    /// <summary>Requires the current user to see the corporate cards (a manager).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user may not see the cards.</exception>
    public async Task EnsureCardViewerAsync(CancellationToken cancellationToken)
    {
        if (!await IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw ExpenseErrors.Forbidden();
        }
    }

    /// <summary>Requires the current user to reconcile the corporate cards (finance).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user may not reconcile the cards.</exception>
    public async Task EnsureReconcilerAsync(CancellationToken cancellationToken)
    {
        if (!await IsFinanceAsync(cancellationToken).ConfigureAwait(false))
        {
            throw ExpenseErrors.Forbidden();
        }
    }

    /// <summary>Lists the active members of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers of the users.</returns>
    public async Task<IReadOnlyList<Guid>> ListMemberIdsAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? Guid.Empty;
        var rows = await memberships.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(m => !m.IsSuspended).Select(m => m.UserId).Distinct()];
    }

    private static bool HasRoleOrGrant(TenantMembership membership, string[] roles, string[] grants) =>
        roles.Contains(membership.Role, StringComparer.Ordinal) || membership.Permissions.Any(p => grants.Contains(p, StringComparer.Ordinal));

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
