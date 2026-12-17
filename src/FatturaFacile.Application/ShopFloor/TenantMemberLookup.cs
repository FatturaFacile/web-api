// <copyright file="TenantMemberLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ShopFloor;

/// <summary>Checks that an operator is an active member of the current tenant.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The tenants.</param>
public sealed class TenantMemberLookup(IRepository<TenantMembership> memberships, ITenantProvider tenants)
{
    /// <summary>Tells whether the user is an active member.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for an active member.</returns>
    public async Task<bool> ExistsAsync(Guid userId, CancellationToken cancellationToken) =>
        tenants.TenantId is { } tenantId
        && await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
}
