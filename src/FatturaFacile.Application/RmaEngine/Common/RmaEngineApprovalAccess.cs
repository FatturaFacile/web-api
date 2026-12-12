// <copyright file="RmaEngineApprovalAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.RmaEngine.Common;

/// <summary>
/// Tells who may approve or reject a return, settle it and change the policies (Laravel "RmaPolicy::mayApprove"): owners, administrators
/// and members granted "rma_engine.approve" or "rma_engine.*". The module access decides who reads and writes.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RmaEngineApprovalAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    /// <summary>The permission that allows approving returns.</summary>
    public const string ApprovePermission = "rma_engine.approve";

    /// <summary>The permission that allows everything of the RMA engine.</summary>
    public const string AllPermission = "rma_engine.*";

    private static readonly IReadOnlyList<string> ApproverRoles = [TenantRoles.Owner, TenantRoles.Admin];

    /// <summary>
    /// Tells whether the caller may approve returns.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> for an approver.</returns>
    public Task<bool> IsApproverAsync(CancellationToken cancellationToken) => IsApproverCoreAsync(cancellationToken);

    /// <summary>
    /// Requires that the caller may approve returns.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the caller is an approver.</returns>
    /// <exception cref="ForbiddenAccessException">The caller is not an approver.</exception>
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
