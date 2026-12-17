// <copyright file="PrjAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Common;

/// <summary>
/// Narrows the management actions to the managers of the company (owner, admin, project manager role) and to the project
/// manager of the project.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The tenant.</param>
public sealed class PrjAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] ManagerRoles = [TenantRoles.Owner, TenantRoles.Admin, "project_manager"];
    private static readonly string[] SelfApprovalRoles = [TenantRoles.Owner, TenantRoles.Admin];

    /// <summary>Refuses a caller who is not a manager of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The caller may not manage.</exception>
    public async Task EnsureManagerAsync(CancellationToken cancellationToken)
    {
        if (!await IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }

    /// <summary>Refuses a caller who is neither a manager of the company nor the project manager.</summary>
    /// <param name="project">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureCanManageAsync(PrjProject project, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return ManageAsync(project, cancellationToken);
    }

    /// <summary>Tells whether the caller may also approve their own work.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the caller owns or administers the company.</returns>
    public Task<bool> CanApproveOwnWorkAsync(CancellationToken cancellationToken) => HasRoleAsync(SelfApprovalRoles, cancellationToken);

    /// <summary>Tells whether the caller manages projects.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the caller is a manager.</returns>
    public Task<bool> IsManagerAsync(CancellationToken cancellationToken) => HasRoleAsync(ManagerRoles, cancellationToken);

    private async Task<bool> HasRoleAsync(string[] roles, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.Any(m => !m.IsSuspended && roles.Contains(m.Role, StringComparer.Ordinal));
    }

    private async Task ManageAsync(PrjProject project, CancellationToken cancellationToken)
    {
        if (project.ProjectManagerUserId != currentUser.UserId)
        {
            await EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
