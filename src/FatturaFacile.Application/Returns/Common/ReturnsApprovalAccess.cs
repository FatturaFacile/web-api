// <copyright file="ReturnsApprovalAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Returns.Common;

/// <summary>
/// Tells whether the user approves the returns of the company (Laravel "ReturnsPolicy::approve"): an owner, an administrator or a
/// member granted "returns.approve" or "returns.*". The approvers authorise a return, accept it after its window and issue its
/// credit note.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The user of the request.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class ReturnsApprovalAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    /// <summary>The permission that makes a member an approver of the returns.</summary>
    public const string ApprovePermission = "returns.approve";

    /// <summary>The permission that grants every right on the returns.</summary>
    public const string AllPermission = "returns.*";

    private static readonly IReadOnlyList<string> ApproverRoles = [TenantRoles.Owner, TenantRoles.Admin];

    /// <summary>
    /// Determines whether the user is an approver of the returns.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> for an approver.</returns>
    public Task<bool> IsApproverAsync(CancellationToken cancellationToken) => IsApproverCoreAsync(cancellationToken);

    /// <summary>
    /// Refuses the user who is not an approver of the returns.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user is an approver.</returns>
    /// <exception cref="ForbiddenAccessException">The user is not an approver.</exception>
    public Task EnsureApproverAsync(CancellationToken cancellationToken) => EnsureApproverCoreAsync(cancellationToken);

    private async Task<bool> IsApproverCoreAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.Any(m => !m.IsSuspended
            && (ApproverRoles.Contains(m.Role, StringComparer.Ordinal)
                || m.Permissions.Contains(ApprovePermission, StringComparer.Ordinal)
                || m.Permissions.Contains(AllPermission, StringComparer.Ordinal)));
    }

    private async Task EnsureApproverCoreAsync(CancellationToken cancellationToken)
    {
        if (!await IsApproverCoreAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }
}
