// <copyright file="RuleTierWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Checks that a rule has a rate and replaces its tiers.
/// </summary>
/// <param name="tiers">The tiers.</param>
public sealed class RuleTierWriter(IRepository<CommissionRuleTier> tiers)
{
    /// <summary>Checks the rate of a rule: a fixed rule needs an amount, a percentage rule contiguous tiers or a percentage.</summary>
    /// <param name="rateType">The kind of rule.</param>
    /// <param name="rate">The percentage the rule will have.</param>
    /// <param name="fixedAmount">The fixed amount the rule will have.</param>
    /// <param name="bands">The tiers the rule will have.</param>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The rule is not valid.</exception>
    public static void Assert(string rateType, decimal? rate, decimal? fixedAmount, IReadOnlyList<CommissionTierBand> bands)
    {
        ArgumentNullException.ThrowIfNull(bands);
        if (string.Equals(rateType, RateTypes.Fixed, StringComparison.Ordinal))
        {
            if (fixedAmount is null)
            {
                throw AgentCommissionsErrors.RateMissing("A fixed rule needs an amount.");
            }

            return;
        }

        if (bands.Count > 0)
        {
            if (!TieredRateCalculator.IsContiguous(bands))
            {
                throw AgentCommissionsErrors.TiersRefused();
            }

            return;
        }

        if (rate is null)
        {
            throw AgentCommissionsErrors.RateMissing("A percentage rule needs a rate.");
        }
    }

    /// <summary>Gets the tiers of a rule as bands ordered by their start.</summary>
    /// <param name="ruleId">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bands.</returns>
    public async Task<IReadOnlyList<CommissionTierBand>> BandsOfAsync(Guid ruleId, CancellationToken cancellationToken)
    {
        var rows = await tiers.ListAsync(t => t.RuleId == ruleId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(t => t.ThresholdFrom).Select(t => new CommissionTierBand(t.ThresholdFrom, t.ThresholdTo, t.Rate))];
    }

    /// <summary>Replaces the tiers of a rule.</summary>
    /// <param name="ruleId">The rule.</param>
    /// <param name="bands">The new tiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are tracked.</returns>
    public Task ReplaceAsync(Guid ruleId, IReadOnlyList<CommissionTierBand> bands, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bands);
        return ReplaceCoreAsync(ruleId, bands, cancellationToken);
    }

    /// <summary>Deletes the tiers of a rule.</summary>
    /// <param name="ruleId">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are tracked.</returns>
    public async Task RemoveAsync(Guid ruleId, CancellationToken cancellationToken)
    {
        foreach (var tier in await tiers.ListAsync(t => t.RuleId == ruleId, cancellationToken).ConfigureAwait(false))
        {
            tiers.Remove(tier);
        }
    }

    private async Task ReplaceCoreAsync(Guid ruleId, IReadOnlyList<CommissionTierBand> bands, CancellationToken cancellationToken)
    {
        await RemoveAsync(ruleId, cancellationToken).ConfigureAwait(false);
        foreach (var band in bands)
        {
            await tiers.AddAsync(new CommissionRuleTier(ruleId, band.From, band.To, band.Rate), cancellationToken).ConfigureAwait(false);
        }
    }
}
