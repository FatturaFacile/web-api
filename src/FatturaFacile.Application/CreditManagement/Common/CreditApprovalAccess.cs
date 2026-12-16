// <copyright file="CreditApprovalAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Common;

/// <summary>
/// Tells whether the current user decides credit limits (the Laravel policy ability "approve" of the credit management):
/// owners and administrators, and the members granted "credit-management.approve", "credit-management.*" or "*".
/// </summary>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class CreditApprovalAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    /// <summary>The permission that allows the decisions.</summary>
    public const string ApprovePermission = "credit-management.approve";

    private const string ModuleWildcard = "credit-management.*";

    private static readonly string[] ApproverRoles = [TenantRoles.Owner, TenantRoles.Admin];

    private static readonly string[] Grants = [ApprovePermission, ModuleWildcard, TenantRoles.Wildcard];

    /// <summary>Tells whether the current user decides credit limits.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> for an approver.</returns>
    public async Task<bool> IsApproverAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.Any(m => !m.IsSuspended
            && (ApproverRoles.Contains(m.Role, StringComparer.Ordinal) || m.Permissions.Any(p => Grants.Contains(p, StringComparer.Ordinal))));
    }

    /// <summary>Fails with a 403 unless the current user decides credit limits.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user is an approver.</returns>
    /// <exception cref="ForbiddenAccessException">The user is not an approver.</exception>
    public async Task EnsureApproverAsync(CancellationToken cancellationToken)
    {
        if (!await IsApproverAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }
}
