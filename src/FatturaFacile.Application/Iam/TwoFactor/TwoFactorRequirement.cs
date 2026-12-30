// <copyright file="TwoFactorRequirement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Decides whether the security policy of the active tenant requires a second factor from a member.
/// </summary>
/// <param name="policies">The policy provider.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class TwoFactorRequirement(ISecurityPolicyProvider policies, IRepository<TenantMembership> memberships, ITenantProvider tenantProvider)
{
    /// <summary>
    /// The policy entry that stands for every member.
    /// </summary>
    public const string EveryMember = "*";

    /// <summary>
    /// Determines whether a second factor is required from a user: by the active tenant, or by any tenant of the user when
    /// there is no tenant context (the account routes).
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when required.</returns>
    public async Task<bool> IsRequiredAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (tenantProvider.TenantId is { } active)
        {
            return await IsRequiredByAsync(active, userId, cancellationToken).ConfigureAwait(false);
        }

        var all = await memberships.ListAsync(m => m.UserId == userId, cancellationToken).ConfigureAwait(false);
        try
        {
            foreach (var tenantId in all.Select(m => m.TenantId).Distinct())
            {
                // The policy of a company is read within that company
                tenantProvider.SetTenant(tenantId);
                if (await IsRequiredByAsync(tenantId, userId, cancellationToken).ConfigureAwait(false))
                {
                    return true;
                }
            }

            return false;
        }
        finally
        {
            tenantProvider.SetTenant(tenantId: null);
        }
    }

    private async Task<bool> IsRequiredByAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken)
    {
        var policy = await policies.ForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
        if (policy.TwoFactorRoles.Count == 0)
        {
            return false;
        }

        if (policy.TwoFactorRoles.Contains(EveryMember, StringComparer.Ordinal))
        {
            return true;
        }

        var rows = await memberships.ListAsync(m => m.UserId == userId && m.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        return rows.Any(m => policy.TwoFactorRoles.Contains(m.Role, StringComparer.Ordinal));
    }
}
