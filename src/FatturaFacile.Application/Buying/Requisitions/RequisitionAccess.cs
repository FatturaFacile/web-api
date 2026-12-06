// <copyright file="RequisitionAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The authorization rules of the requisitions (Laravel "Mod044PurchaseRequisitionPolicy" and the legacy
/// "PurchaseRequisitionPolicy"): the requester, the creator or a procurement manager edits, deletes and submits; a conversion
/// needs a procurement role.
/// </summary>
/// <param name="memberships">The membership repository.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RequisitionAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly IReadOnlyList<string> Managers = [TenantRoles.Owner, TenantRoles.Admin, "purchasing", "procurement_manager"];

    private static readonly IReadOnlyList<string> Converters = [TenantRoles.Owner, TenantRoles.Admin, "purchasing", "procurement_manager", TenantRoles.Accountant];

    /// <summary>
    /// Gets the caller.
    /// </summary>
    /// <returns>The user identifier.</returns>
    /// <exception cref="ForbiddenAccessException">The caller is not signed in.</exception>
    public Guid RequireUserId() => currentUser.UserId ?? throw new ForbiddenAccessException();

    /// <summary>
    /// Finds the role of the caller in the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The role, or <see langword="null"/>.</returns>
    public async Task<string?> RoleAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return null;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.Select(m => m.Role).FirstOrDefault();
    }

    /// <summary>
    /// Fails unless the caller may change the requisition (v1: requester, creator or manager; legacy: any member).
    /// </summary>
    /// <param name="requisition">The requisition.</param>
    /// <param name="legacy">Whether the legacy rules apply.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when allowed.</returns>
    /// <exception cref="ForbiddenAccessException">The caller may not change it.</exception>
    public Task EnsureCanChangeAsync(PurchaseRequisition requisition, bool legacy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        return EnsureCoreAsync(legacy || IsOwnerOf(requisition) ? null : Managers, cancellationToken);
    }

    /// <summary>
    /// Fails unless the caller may convert requisitions.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when allowed.</returns>
    /// <exception cref="ForbiddenAccessException">The caller may not convert.</exception>
    public Task EnsureCanConvertAsync(CancellationToken cancellationToken) => EnsureCoreAsync(Converters, cancellationToken);

    /// <summary>
    /// Determines whether the caller made the requisition (requester or creator).
    /// </summary>
    /// <param name="requisition">The requisition.</param>
    /// <returns><see langword="true"/> for the requester or the creator.</returns>
    public bool IsOwnerOf(PurchaseRequisition requisition)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        return currentUser.UserId is { } id && (id == requisition.RequesterUserId || id == requisition.CreatedBy);
    }

    private async Task EnsureCoreAsync(IReadOnlyList<string>? allowedRoles, CancellationToken cancellationToken)
    {
        if (allowedRoles is null)
        {
            return;
        }

        var role = await RoleAsync(cancellationToken).ConfigureAwait(false);
        if (role is null || !allowedRoles.Contains(role, StringComparer.Ordinal))
        {
            throw new ForbiddenAccessException();
        }
    }
}
