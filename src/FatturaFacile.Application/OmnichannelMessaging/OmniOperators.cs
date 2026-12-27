// <copyright file="OmniOperators.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The members of the company who can take conversations.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="members">The member accounts.</param>
/// <param name="tenant">The active tenant.</param>
public sealed class OmniOperators(IRepository<TenantMembership> memberships, IMemberDirectory members, ITenantProvider tenant)
{
    /// <summary>Lists the operators by name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The operators; suspended members are left out.</returns>
    public async Task<IReadOnlyList<OmniOperatorDto>> ListAsync(CancellationToken cancellationToken)
    {
        if (tenant.TenantId is not { } id)
        {
            return [];
        }

        var rows = await memberships.ListAsync(m => m.TenantId == id && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        var accounts = await members.ListAsync([.. rows.Select(m => m.UserId).Distinct()], cancellationToken).ConfigureAwait(false);
        return [.. accounts.OrderBy(a => a.Name, StringComparer.Ordinal).Select(a => new OmniOperatorDto(a.Id, a.Name))];
    }
}
