// <copyright file="CollectorDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Collection;

/// <summary>Knows who can be given a collection case: the members of the active company (Laravel rule "tenantUser").</summary>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class CollectorDirectory(IRepository<TenantMembership> memberships, ITenantProvider tenants)
{
    /// <summary>Fails unless the collector, when one is given, is a member of the active company.</summary>
    /// <param name="collectorId">The collector, or <see langword="null"/> for none.</param>
    /// <param name="field">The field that holds the collector.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the collector is a member.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The collector is not a member of the company.</exception>
    public async Task EnsureMemberAsync(Guid? collectorId, string field, CancellationToken cancellationToken)
    {
        if (collectorId is not { } userId)
        {
            return;
        }

        var tenantId = tenants.TenantId;
        if (tenantId is null || !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false))
        {
            throw CreditManagementErrors.CollectorUnknown(field);
        }
    }
}
