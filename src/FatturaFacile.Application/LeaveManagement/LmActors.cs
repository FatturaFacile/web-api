// <copyright file="LmActors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Decides who manages the leave configuration of the company (the "manageConfiguration" rule of leave management): the owner,
/// the administrators, human resources, payroll and the department managers, or a member holding a leave management grant.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenant">The tenant.</param>
public sealed class LmActors(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenant)
{
    private static readonly string[] ManagerRoles = [TenantRoles.Owner, TenantRoles.Admin, LmApproverRoles.Hr, LmApproverRoles.Payroll, LmApproverRoles.DepartmentManager];

    private static readonly string[] ManagerGrants = [TenantRoles.Wildcard, "leave_management.*", "leave_management.write", "hr.write"];

    private static readonly string[] DeciderGrants = [TenantRoles.Wildcard, "leave_management.*", "leave_management.approve", "hr.write"];

    private bool? _manager;

    private bool? _decider;

    /// <summary>Gets the current user.</summary>
    /// <returns>The identifier of the user.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">Nobody is signed in.</exception>
    public Guid RequireUserId() => currentUser.UserId ?? throw LmErrors.Forbidden();

    /// <summary>Tells whether the current user manages the leave configuration.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for a manager.</returns>
    public async Task<bool> IsManagerAsync(CancellationToken cancellationToken)
    {
        if (_manager is { } known)
        {
            return known;
        }

        var found = currentUser.UserId is { } userId
            && await MembershipAsync(userId, cancellationToken).ConfigureAwait(false) is { } membership
            && (ManagerRoles.Contains(membership.Role, StringComparer.Ordinal) || membership.Permissions.Any(p => ManagerGrants.Contains(p, StringComparer.Ordinal)));
        _manager = found;
        return found;
    }

    /// <summary>Tells whether the current user may decide any leave request: the managers' roles, or a member holding the approve grant.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for a decider.</returns>
    public async Task<bool> CanDecideAsync(CancellationToken cancellationToken)
    {
        if (_decider is { } known)
        {
            return known;
        }

        var found = currentUser.UserId is { } userId
            && await MembershipAsync(userId, cancellationToken).ConfigureAwait(false) is { } membership
            && (ManagerRoles.Contains(membership.Role, StringComparer.Ordinal) || membership.Permissions.Any(p => DeciderGrants.Contains(p, StringComparer.Ordinal)));
        _decider = found;
        return found;
    }

    /// <summary>Requires the current user to manage the leave configuration.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user does not manage the leave configuration.</exception>
    public async Task EnsureManagerAsync(CancellationToken cancellationToken)
    {
        if (!await IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw LmErrors.Forbidden();
        }
    }

    /// <summary>Gets the role of a user in the company.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The role, or null when the user is not an active member.</returns>
    public async Task<string?> RoleOfAsync(Guid userId, CancellationToken cancellationToken) =>
        (await MembershipAsync(userId, cancellationToken).ConfigureAwait(false))?.Role;

    /// <summary>Tells whether a user is an active member of the company.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for a member.</returns>
    public async Task<bool> IsMemberAsync(Guid userId, CancellationToken cancellationToken) =>
        await MembershipAsync(userId, cancellationToken).ConfigureAwait(false) is not null;

    private async Task<TenantMembership?> MembershipAsync(Guid userId, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? Guid.Empty;
        return (await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(m => !m.IsSuspended);
    }
}
