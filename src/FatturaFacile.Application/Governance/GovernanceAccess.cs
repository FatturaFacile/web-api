// <copyright file="GovernanceAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Governance;

/// <summary>
/// The decisions of the governance policy: owners, administrators, accountants and members granted "governance.manage"
/// keep the register and the library; management decisions belong to owners, administrators and "governance.approve".
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The acting user.</param>
/// <param name="tenant">The active tenant.</param>
public sealed class GovernanceAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenant)
{
    private static readonly string[] ManagerRoles = [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant];
    private static readonly string[] ManagerGrants = [TenantRoles.Wildcard, "governance.manage", "governance.*"];
    private static readonly string[] ApproverRoles = [TenantRoles.Owner, TenantRoles.Admin];
    private static readonly string[] ApproverGrants = [TenantRoles.Wildcard, "governance.approve", "governance.*"];

    /// <summary>Gets the acting user.</summary>
    public Guid? UserId => currentUser.UserId;

    /// <summary>Refuses members who do not keep the register and the library.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureManagerAsync(CancellationToken cancellationToken) => EnsureAsync(ManagerRoles, ManagerGrants, cancellationToken);

    /// <summary>Refuses members who do not take management decisions.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureApproverAsync(CancellationToken cancellationToken) => EnsureAsync(ApproverRoles, ApproverGrants, cancellationToken);

    private async Task EnsureAsync(string[] roles, string[] grants, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenant.TenantId is not { } tenantId)
        {
            throw GovernanceErrors.Forbidden();
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        if (!rows.Any(m => !m.IsSuspended && (roles.Contains(m.Role, StringComparer.Ordinal) || m.Permissions.Any(p => grants.Contains(p, StringComparer.Ordinal)))))
        {
            throw GovernanceErrors.Forbidden();
        }
    }
}
