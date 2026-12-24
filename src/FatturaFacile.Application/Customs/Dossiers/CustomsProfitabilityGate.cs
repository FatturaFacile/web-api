// <copyright file="CustomsProfitabilityGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>
/// Costs and results of a dossier are for finance and the customs desk, not for everyone who may read the module
/// (Laravel "CustomsPolicy::viewProfitability").
/// </summary>
/// <param name="memberships">The company memberships.</param>
/// <param name="user">The caller.</param>
/// <param name="tenant">The active company.</param>
public sealed class CustomsProfitabilityGate(IRepository<TenantMembership> memberships, ICurrentUserService user, ITenantProvider tenant)
{
    private static readonly string[] Roles = ["owner", "admin", "accountant", "customs"];

    private static readonly string[] Permissions = ["*", "gl.*", "customs.ledger", "customs.profitability"];

    /// <summary>Determines whether a membership may see costs and results.</summary>
    /// <param name="role">The role.</param>
    /// <param name="granted">The permissions.</param>
    /// <returns><see langword="true"/> when allowed.</returns>
    public static bool Allows(string role, IReadOnlyCollection<string> granted)
    {
        ArgumentNullException.ThrowIfNull(granted);
        return Roles.Contains(role, StringComparer.Ordinal) || Permissions.Any(granted.Contains);
    }

    /// <summary>Determines whether the caller may see costs and results.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when allowed.</returns>
    public async Task<bool> IsAllowedAsync(CancellationToken cancellationToken)
    {
        if (user.UserId is not { } userId || tenant.TenantId is not { } tenantId)
        {
            return false;
        }

        var found = await memberships
            .ListAsync(m => m.UserId == userId && m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken)
            .ConfigureAwait(false);
        return found.Count > 0 && Allows(found[0].Role, found[0].Permissions);
    }
}
