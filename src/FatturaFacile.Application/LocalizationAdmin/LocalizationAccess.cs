// <copyright file="LocalizationAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Members read the localization of their company; owners, administrators and ERP consultants change it.</summary>
/// <param name="currentUser">The acting user.</param>
/// <param name="tenant">The active tenant.</param>
/// <param name="memberships">The memberships.</param>
public sealed class LocalizationAccess(ICurrentUserService currentUser, ITenantProvider tenant, IRepository<TenantMembership> memberships)
{
    private static readonly HashSet<string> Writers = [with(StringComparer.Ordinal), TenantRoles.Owner, TenantRoles.Admin, "erp_consultant"];

    /// <summary>Gets the active tenant.</summary>
    /// <returns>The tenant.</returns>
    /// <exception cref="BadRequestException">No tenant is active.</exception>
    public Guid GetTenantId() => tenant.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");

    /// <summary>Gets the acting user.</summary>
    /// <returns>The user.</returns>
    /// <exception cref="UnauthenticatedException">Nobody is signed in.</exception>
    public Guid GetUserId() => currentUser.UserId ?? throw new UnauthenticatedException();

    /// <summary>Refuses the request unless the user may change the localization of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The role does not allow it.</exception>
    public async Task RequireWriterAsync(CancellationToken cancellationToken)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();
        var found = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        var allowed = found.Any(m => Writers.Contains(m.Role));
        if (!allowed)
        {
            throw new ForbiddenAccessException();
        }
    }
}
