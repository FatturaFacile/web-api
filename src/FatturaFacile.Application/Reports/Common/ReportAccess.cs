// <copyright file="ReportAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Reports.Common;

/// <summary>
/// Resolves the company and the user of a report request and tells whether a user administers the company.
/// </summary>
/// <param name="tenants">The active tenant.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="memberships">The memberships.</param>
public sealed class ReportAccess(ITenantProvider tenants, ICurrentUserService currentUser, IRepository<TenantMembership> memberships)
{
    private static readonly string[] AdministratorRoles = [TenantRoles.Owner, TenantRoles.Admin];

    /// <summary>Gets the active company.</summary>
    /// <returns>The tenant identifier.</returns>
    /// <exception cref="BadRequestException">There is no tenant context.</exception>
    public Guid RequireTenant() => tenants.TenantId ?? throw ReportErrors.TenantRequired();

    /// <summary>Gets the signed-in user.</summary>
    /// <returns>The user identifier.</returns>
    /// <exception cref="UnauthenticatedException">Nobody is signed in.</exception>
    public Guid RequireUser() => currentUser.UserId ?? throw new UnauthenticatedException();

    /// <summary>Determines whether a user is an owner or an administrator of the active company.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> for an active owner or administrator.</returns>
    public Task<bool> IsAdministratorAsync(Guid userId, CancellationToken cancellationToken) =>
        IsAdministratorCoreAsync(userId, cancellationToken);

    /// <summary>Determines whether a user is an active member of the active company.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> for an active member.</returns>
    public Task<bool> IsMemberAsync(Guid userId, CancellationToken cancellationToken)
    {
        var tenantId = RequireTenant();
        return memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken);
    }

    private async Task<bool> IsAdministratorCoreAsync(Guid userId, CancellationToken cancellationToken)
    {
        var tenantId = RequireTenant();
        var roles = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        return roles.Any(m => AdministratorRoles.Contains(m.Role, StringComparer.Ordinal));
    }
}
