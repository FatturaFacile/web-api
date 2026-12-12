// <copyright file="InventoryManagerAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// Tells whether the current user is an inventory manager (the legacy gate "inventory.manage" and "InventoryManagers": the
/// owner or an admin of the active tenant).
/// </summary>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class InventoryManagerAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] ManagerRoles = [TenantRoles.Owner, TenantRoles.Admin];

    private static readonly string[] FinanceRoles = [TenantRoles.Owner, TenantRoles.Accountant];

    /// <summary>
    /// Gets the current user, which the handlers record as the author of a change.
    /// </summary>
    public Guid? UserId => currentUser.UserId;

    /// <summary>
    /// Tells whether the current user is an owner or accountant of the active tenant: the finance approver of a count.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> for a finance approver.</returns>
    public async Task<bool> IsFinanceApproverAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.Any(m => !m.IsSuspended && FinanceRoles.Contains(m.Role, StringComparer.Ordinal));
    }

    /// <summary>
    /// Tells whether the current user is an owner or admin of the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> for a manager.</returns>
    public async Task<bool> IsManagerAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.Any(m => !m.IsSuspended && ManagerRoles.Contains(m.Role, StringComparer.Ordinal));
    }

    /// <summary>
    /// Tells whether the current user holds a permission in the active tenant: an owner or admin holds every permission, another
    /// member needs the permission itself, "*" or the wildcard of its module ("inventory.*").
    /// </summary>
    /// <param name="permission">The permission, for example "inventory.book.export".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the user holds the permission.</returns>
    public Task<bool> HoldsAsync(string permission, CancellationToken cancellationToken) =>
        currentUser.UserId is { } userId ? UserHoldsAsync(userId, permission, cancellationToken) : Task.FromResult(false);

    /// <summary>
    /// Tells whether a user holds a permission in the active tenant, by the same rule as <see cref="HoldsAsync"/>.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="permission">The permission, for example "inventory.override-fefo".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the user holds the permission.</returns>
    public async Task<bool> UserHoldsAsync(Guid userId, string permission, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);
        if (tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        var accepted = new List<string> { "*", permission };
        var parts = permission.Split('.');
        for (var length = parts.Length - 1; length > 0; length--)
        {
            accepted.Add($"{string.Join('.', parts.Take(length))}.*");
        }

        return rows.Any(m => !m.IsSuspended
            && (ManagerRoles.Contains(m.Role, StringComparer.Ordinal) || m.Permissions.Any(granted => accepted.Contains(granted, StringComparer.Ordinal))));
    }

    /// <summary>
    /// Tells whether the current user holds a permission, with the legacy "default member" rule: owners and administrators hold
    /// every permission, a member whose permission list is empty holds every permission too, and any other member holds the
    /// permissions that list grants (also through "*" and "group.*" grants).
    /// </summary>
    /// <param name="permission">The permission, like "inventory.lots.block".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the user may.</returns>
    public async Task<bool> HoldsOrDefaultMemberAsync(string permission, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var rows = (await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false))
            .Where(m => !m.IsSuspended)
            .ToList();
        if (rows.Count == 0)
        {
            return false;
        }

        var accepted = new List<string> { "*", permission };
        var parts = permission.Split('.');
        for (var length = parts.Length - 1; length > 0; length--)
        {
            accepted.Add($"{string.Join('.', parts.Take(length))}.*");
        }

        return rows.Exists(m => ManagerRoles.Contains(m.Role, StringComparer.Ordinal)
            || m.Permissions.Count == 0
            || m.Permissions.Any(granted => accepted.Contains(granted, StringComparer.Ordinal)));
    }

    /// <summary>
    /// Fails with a 403 unless the current user is a manager.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user is a manager.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The user is not a manager.</exception>
    public async Task EnsureAsync(CancellationToken cancellationToken)
    {
        if (!await IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.NotManager();
        }
    }
}
