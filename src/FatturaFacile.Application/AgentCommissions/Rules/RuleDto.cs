// <copyright file="RuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// A commission rule with its zone and its tiers.
/// </summary>
/// <param name="Id">The rule.</param>
/// <param name="AgentProfileId">The agent profile; without one the rule applies to every agent.</param>
/// <param name="Name">The name.</param>
/// <param name="ProductCategoryId">The product category.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="ZoneId">The zone.</param>
/// <param name="Zone">The zone, when the rule has one.</param>
/// <param name="RateType">The kind of rule.</param>
/// <param name="Rate">The percentage, as text with four decimals.</param>
/// <param name="FixedAmount">The fixed amount, as text with two decimals.</param>
/// <param name="AccrualBasis">The accrual basis; without one the rule inherits it from the profile.</param>
/// <param name="Priority">The priority: the lowest number wins.</param>
/// <param name="ValidFrom">The first day the rule applies.</param>
/// <param name="ValidTo">The last day the rule applies.</param>
/// <param name="IsActive">Whether the rule is in force.</param>
/// <param name="Tiers">The progressive tiers ordered by their start.</param>
public sealed record RuleDto(
    Guid Id,
    Guid? AgentProfileId,
    string Name,
    Guid? ProductCategoryId,
    Guid? CustomerId,
    Guid? ZoneId,
    RuleZoneDto? Zone,
    string RateType,
    string Rate,
    string? FixedAmount,
    string? AccrualBasis,
    int Priority,
    DateOnly? ValidFrom,
    DateOnly? ValidTo,
    bool IsActive,
    IReadOnlyList<CommissionTierDto> Tiers)
{
    /// <summary>Builds the answer for a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="zone">The zone of the rule.</param>
    /// <param name="tiers">The tiers of the rule.</param>
    /// <returns>The answer.</returns>
    public static RuleDto From(CommissionRule rule, CommissionZone? zone, IEnumerable<CommissionRuleTier> tiers)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(tiers);
        return new RuleDto(
            rule.Id,
            rule.AgentProfileId,
            rule.Name,
            rule.ProductCategoryId,
            rule.CustomerId,
            rule.ZoneId,
            zone is null ? null : RuleZoneDto.From(zone),
            rule.RateType,
            DecimalText.Format(rule.Rate, DecimalText.RateScale),
            DecimalText.FormatOrNull(rule.FixedAmount, DecimalText.AmountScale),
            rule.AccrualBasis,
            rule.Priority,
            rule.ValidFrom,
            rule.ValidTo,
            rule.IsActive,
            [.. tiers.OrderBy(t => t.ThresholdFrom).Select(CommissionTierDto.From)]);
    }
}
