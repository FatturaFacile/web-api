// <copyright file="RebateTierSync.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// Replaces the scale of tiers of an agreement as a whole (Laravel "RebateAgreementService::syncTiers").
/// </summary>
/// <param name="tiers">The tiers.</param>
/// <param name="tenants">The active company.</param>
public sealed class RebateTierSync(IRepository<RebateTier> tiers, ITenantProvider tenants)
{
    /// <summary>Removes the stored tiers of an agreement and adds the ones sent.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="scale">The new scale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are tracked.</returns>
    public Task ReplaceAsync(Guid agreementId, IReadOnlyList<RebateTierInput> scale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(scale);
        return ReplaceCoreAsync(agreementId, scale, cancellationToken);
    }

    private async Task ReplaceCoreAsync(Guid agreementId, IReadOnlyList<RebateTierInput> scale, CancellationToken cancellationToken)
    {
        foreach (var existing in await tiers.ListAsync(t => t.AgreementId == agreementId, cancellationToken).ConfigureAwait(false))
        {
            tiers.Remove(existing);
        }

        foreach (var input in scale)
        {
            var tier = new RebateTier(agreementId, input.ThresholdAmount.Value!.Value, input.RatePercent.Value!.Value, input.FlatAmount.Value);
            tier.AssignTenant(tenants.TenantId);
            await tiers.AddAsync(tier, cancellationToken).ConfigureAwait(false);
        }
    }
}
