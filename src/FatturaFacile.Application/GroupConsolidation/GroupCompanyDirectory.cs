// <copyright file="GroupCompanyDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The companies the caller can add to a perimeter: the active one and those they are a member of.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class GroupCompanyDirectory(
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    ICurrentUserService currentUser,
    ITenantProvider tenantProvider)
{
    /// <summary>Lists the companies by name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The companies.</returns>
    public async Task<IReadOnlyList<GroupCompanyDto>> ListAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        var own = await memberships.ListAsync(m => m.UserId == userId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        List<Guid> ids = [.. own.Select(m => m.TenantId)];
        if (tenantProvider.TenantId is { } active)
        {
            ids.Add(active);
        }

        var rows = await tenants.ListAsync(t => ids.Contains(t.Id), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
                .Select(t => new GroupCompanyDto { TenantId = t.Id, Name = t.Name, Country = t.Country, Currency = t.DefaultCurrency }),
        ];
    }
}
