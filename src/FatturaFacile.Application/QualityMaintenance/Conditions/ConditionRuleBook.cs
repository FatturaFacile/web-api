// <copyright file="ConditionRuleBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Loads, checks and describes condition rules.</summary>
/// <param name="rules">The rules.</param>
/// <param name="assets">The assets.</param>
/// <param name="plans">The maintenance plans.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ConditionRuleBook(IRepository<QmcConditionRule> rules, IRepository<ManagedAsset> assets, IRepository<MaintenancePlan> plans, IMapper mapper)
{
    /// <summary>Loads a rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The rule found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When it does not exist.</exception>
    public async Task<QmcConditionRule> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QmcErrors.ConditionRuleNotFound();

    /// <summary>Checks the thresholds and the plan of a rule about to be saved.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">When they are not coherent.</exception>
    public Task EnsureCoherentAsync(QmcConditionRule rule, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return EnsureCoherentCoreAsync(rule, cancellationToken);
    }

    /// <summary>Describes one rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The description.</returns>
    public async Task<ConditionRuleDto> DescribeAsync(QmcConditionRule rule, CancellationToken cancellationToken) =>
        (await DescribeAsync([rule], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Describes rules.</summary>
    /// <param name="rows">The rules.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The descriptions, in the order given.</returns>
    public Task<IReadOnlyList<ConditionRuleDto>> DescribeAsync(IReadOnlyList<QmcConditionRule> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return DescribeCoreAsync(rows, cancellationToken);
    }

    private async Task EnsureCoherentCoreAsync(QmcConditionRule rule, CancellationToken cancellationToken)
    {
        if (!QmcConditionEvaluator.AreCoherent(rule.Direction, rule.WarningThreshold, rule.CriticalThreshold))
        {
            throw QmcErrors.ThresholdsIncoherent(rule.Direction);
        }

        var assetId = rule.AssetId;
        if (rule.PlanId is { } planId && !await plans.AnyAsync(x => x.Id == planId && x.AssetId == assetId, cancellationToken).ConfigureAwait(false))
        {
            throw QmcErrors.RulePlanNotOfAsset();
        }
    }

    private async Task<IReadOnlyList<ConditionRuleDto>> DescribeCoreAsync(IReadOnlyList<QmcConditionRule> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(x => x.AssetId).Distinct().ToList();
        var byId = (await assets.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var described = rows.Select(x =>
        {
            var asset = byId.GetValueOrDefault(x.AssetId);
            return mapper.Map<ConditionRuleDto>(x) with { AssetCode = asset?.AssetNumber, AssetName = asset?.Name };
        });
        return [.. described];
    }
}
