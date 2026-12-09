// <copyright file="CommissionLinePlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Rules;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Plans the commission of each invoice line (Laravel "CommissionAccrualService::accrue"): the winning rule of the line, then the
/// percentage of the base, the progressive tiers over the turnover of the year, or the fixed amount spread over the lines of the rule.
/// </summary>
/// <param name="entries">The ledger entries.</param>
/// <param name="tiers">The tiers of the rules.</param>
/// <param name="rules">The rule resolver.</param>
public sealed class CommissionLinePlanner(IRepository<CommissionEntry> entries, IRepository<CommissionRuleTier> tiers, RuleResolver rules)
{
    /// <summary>Plans the lines that have no entry yet and a base other than zero.</summary>
    /// <param name="context">The sale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The planned lines, in the order of the invoice lines.</returns>
    public Task<IReadOnlyList<PlannedCommissionLine>> PlanAsync(AccrualContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return PlanCoreAsync(context, cancellationToken);
    }

    private static IReadOnlyList<PlannedCommissionLine> SpreadFixed(List<PlannedCommissionLine> planned, Dictionary<Guid, List<int>> fixedByRule)
    {
        foreach (var indexes in fixedByRule.Values)
        {
            var amount = CommissionMath.Round(planned[indexes[0]].Rule!.FixedAmount ?? 0m);
            var shares = FixedCommissionSpreader.Spread(amount, [.. indexes.Select(i => planned[i].Base)]);
            for (var position = 0; position < indexes.Count; position++)
            {
                planned[indexes[position]] = planned[indexes[position]] with { Commission = shares[position], Rate = null };
            }
        }

        return planned;
    }

    private static PlannedCommissionLine Percentage(PlannedCommissionLine line, decimal rate) =>
        line with { Rate = CommissionMath.Round(rate, CommissionMath.RateScale), Commission = CommissionMath.PercentOf(line.Base, rate) };

    private static bool IsPrimaryInYear(CommissionEntry entry, DateOnly start, DateOnly end) =>
        string.Equals(entry.Role, EntryRoles.Primary, StringComparison.Ordinal) && entry.AccruedOn >= start && entry.AccruedOn <= end;

    private async Task<IReadOnlyList<PlannedCommissionLine>> PlanCoreAsync(AccrualContext context, CancellationToken cancellationToken)
    {
        var planned = new List<PlannedCommissionLine>();
        var fixedByRule = new Dictionary<Guid, List<int>>();
        var running = new Dictionary<Guid, decimal>();
        var tiersOfRule = new Dictionary<Guid, IReadOnlyList<CommissionTierBand>>();
        foreach (var item in context.Lines)
        {
            var baseAmount = CommissionMath.Round(item.LineTotal);
            if (context.Accrued.Contains(item.Id) || baseAmount == 0m)
            {
                continue;
            }

            Guid? category = item.ProductId is { } product && context.CategoryOf.TryGetValue(product, out var found) ? found : null;
            var rule = await rules
                .ResolveAsync(context.Profile, context.Invoice.ContactId, category, context.ZoneIds, context.Invoice.Date, cancellationToken)
                .ConfigureAwait(false);
            var line = new PlannedCommissionLine(item, rule, baseAmount, Rate: null, Commission: 0m);
            if (rule is not null && string.Equals(rule.RateType, RateTypes.Fixed, StringComparison.Ordinal))
            {
                if (!fixedByRule.TryGetValue(rule.Id, out var indexes))
                {
                    fixedByRule[rule.Id] = indexes = [];
                }

                indexes.Add(planned.Count);
            }
            else
            {
                var bands = rule is null ? [] : await TiersOfAsync(rule, tiersOfRule, cancellationToken).ConfigureAwait(false);
                line = bands.Count > 0
                    ? await TieredAsync(context, rule!, line, bands, running, cancellationToken).ConfigureAwait(false)
                    : Percentage(line, rule?.Rate ?? context.FallbackRate);
            }

            planned.Add(line);
        }

        return SpreadFixed(planned, fixedByRule);
    }

    private async Task<PlannedCommissionLine> TieredAsync(
        AccrualContext context,
        CommissionRule rule,
        PlannedCommissionLine line,
        IReadOnlyList<CommissionTierBand> bands,
        Dictionary<Guid, decimal> running,
        CancellationToken cancellationToken)
    {
        if (!running.TryGetValue(rule.Id, out var before))
        {
            before = await CumulativeBaseAsync(context.Profile, rule, context.Invoice.Date, cancellationToken).ConfigureAwait(false);
        }

        var tiered = TieredRateCalculator.Calculate(line.Base, before, bands);
        running[rule.Id] = before + line.Base;
        return line with { Commission = tiered.Commission, Rate = tiered.EffectiveRate };
    }

    private async Task<IReadOnlyList<CommissionTierBand>> TiersOfAsync(CommissionRule rule, Dictionary<Guid, IReadOnlyList<CommissionTierBand>> cache, CancellationToken cancellationToken)
    {
        if (cache.TryGetValue(rule.Id, out var known))
        {
            return known;
        }

        var ruleId = rule.Id;
        var rows = await tiers.ListAsync(t => t.RuleId == ruleId, cancellationToken).ConfigureAwait(false);
        return cache[rule.Id] = [.. rows.OrderBy(t => t.ThresholdFrom).Select(t => new CommissionTierBand(t.ThresholdFrom, t.ThresholdTo, t.Rate))];
    }

    private async Task<decimal> CumulativeBaseAsync(AgentProfile profile, CommissionRule rule, DateOnly on, CancellationToken cancellationToken)
    {
        var profileId = profile.Id;
        var ruleId = rule.Id;
        var start = new DateOnly(on.Year, 1, 1);
        var end = new DateOnly(on.Year, 12, 31);
        var ofProfile = await entries.ListAsync(e => e.AgentProfileId == profileId && e.RuleId == ruleId, cancellationToken).ConfigureAwait(false);
        var sum = ofProfile.Where(e => IsPrimaryInYear(e, start, end)).Sum(e => e.BaseAmount);
        return CommissionMath.Round(CommissionMath.Round(sum, 4));
    }
}
