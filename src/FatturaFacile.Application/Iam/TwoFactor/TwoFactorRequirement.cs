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
    /// Determines whether the active tenant requires a second factor from a user.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when required.</returns>
    public async Task<bool> IsRequiredAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (tenantProvider.TenantId is not { } tenantId)
        {
            return false;
        }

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
