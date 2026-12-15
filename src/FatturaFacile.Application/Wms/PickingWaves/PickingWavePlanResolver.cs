// <copyright file="PickingWavePlanResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.PickingWaveRules;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Turns the typed filters and the saved rule of a request into criteria and strategy.</summary>
/// <param name="rules">The wave rules.</param>
public sealed class PickingWavePlanResolver(IRepository<PickingWaveRule> rules)
{
    /// <summary>Resolves a request; an empty rule identifier means no rule.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The input of the wave.</returns>
    public Task<PickingWavePlanInput> ResolveAsync(PreviewPickingWaveQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ResolveCoreAsync(filters, cancellationToken);
    }

    private async Task<PickingWavePlanInput> ResolveCoreAsync(PreviewPickingWaveQuery filters, CancellationToken cancellationToken)
    {
        PickingWaveRule? rule = null;
        if (filters.RuleId != Guid.Empty)
        {
            rule = await rules.GetByIdAsync(filters.RuleId, cancellationToken).ConfigureAwait(false)
                ?? throw WmsErrors.PickingWaveRuleNotFound();
            if (!rule.IsActive)
            {
                throw WmsErrors.PickingWaveRuleInactive();
            }
        }

        var strategy = filters.Strategy.Value ?? rule?.DefaultPickingStrategy ?? WmsPickingStrategies.Wave;
        return new PickingWavePlanInput(rule, strategy, PickingWaveCriteriaFactory.Create(rule, filters));
    }
}
