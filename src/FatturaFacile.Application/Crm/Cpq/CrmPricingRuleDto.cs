// <copyright file="CrmPricingRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>A pricing rule.</summary>
/// <param name="Id">The id.</param>
/// <param name="Name">The name.</param>
/// <param name="RuleType">The kind.</param>
/// <param name="MinQuantity">The minimum quantity.</param>
/// <param name="PartnerTierCode">The partner tier.</param>
/// <param name="DiscountPercent">The discount percentage.</param>
/// <param name="Priority">The priority.</param>
/// <param name="ValidFrom">The first day of validity.</param>
/// <param name="ValidTo">The last day of validity.</param>
/// <param name="IsActive">Whether the rule applies.</param>
public sealed record CrmPricingRuleDto(
    Guid Id,
    string Name,
    string RuleType,
    decimal MinQuantity,
    string? PartnerTierCode,
    decimal DiscountPercent,
    int Priority,
    DateOnly? ValidFrom,
    DateOnly? ValidTo,
    bool IsActive)
{
    /// <summary>Builds the answer of a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The answer.</returns>
    public static CrmPricingRuleDto From(CrmPricingRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return new CrmPricingRuleDto(rule.Id, rule.Name, rule.RuleType, rule.MinQuantity, rule.PartnerTierCode, rule.DiscountPercent, rule.Priority, rule.ValidFrom, rule.ValidTo, rule.IsActive);
    }
}
