// <copyright file="DemurrageRuleResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>Picks the terms: counterparty and type, counterparty, tier and type, tier, container type default.</summary>
public static class DemurrageRuleResolver
{
    /// <summary>The terms of a container type for a counterparty on a day.</summary>
    /// <param name="rules">Free-days rules to choose from.</param>
    /// <param name="type">The type.</param>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Identifier of the counterparty contact.</param>
    /// <param name="on">Day the rule is evaluated for.</param>
    /// <returns>The demurrage terms.</returns>
    public static DemurrageTerms Resolve(IEnumerable<RtiDemurrageRule> rules, RtiContainerType type, string counterpartyType, Guid? counterpartyId, DateOnly on)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(type);
        var best = rules
            .Where(r => r.IsActive && string.Equals(r.CounterpartyType, counterpartyType, StringComparison.Ordinal) && IsValidOn(r, on))
            .Select(r => (Rule: r, Rank: Rank(r, type.Id, counterpartyId)))
            .Where(c => c.Rank > 0)
            .OrderBy(c => c.Rank)
            .ThenByDescending(c => c.Rule.ValidFrom ?? DateOnly.MinValue)
            .FirstOrDefault();
        if (best.Rule is not { } rule)
        {
            return new DemurrageTerms(type.DefaultFreeDays, type.DefaultDailyDemurrageRate, GraceDays: 0, BuyoutThresholdDays: null, type.ReplacementValue, type.Currency, "container_type_default");
        }

        var source = best.Rank switch
        {
            1 => "counterparty_type_rule",
            2 => "counterparty_rule",
            3 => "tier_type_rule",
            _ => "tier_rule",
        };
        return new DemurrageTerms(
            rule.FreeDays,
            rule.DailyDemurrageRate,
            rule.GracePeriodDays,
            rule.BuyoutThresholdDays,
            rule.ReplacementUnitPrice ?? type.ReplacementValue,
            string.IsNullOrEmpty(rule.Currency) ? type.Currency : rule.Currency,
            source);
    }

    private static int Rank(RtiDemurrageRule rule, Guid typeId, Guid? counterpartyId)
    {
        var typeSpecific = rule.ContainerTypeId is not null;
        if (typeSpecific && rule.ContainerTypeId != typeId)
        {
            return 0;
        }

        if (rule.CounterpartyId is null)
        {
            return typeSpecific ? 3 : 4;
        }

        var own = typeSpecific ? 1 : 2;
        return rule.CounterpartyId == counterpartyId ? own : 0;
    }

    private static bool IsValidOn(RtiDemurrageRule rule, DateOnly on) =>
        (rule.ValidFrom is null || rule.ValidFrom <= on) && (rule.ValidTo is null || rule.ValidTo >= on);
}
