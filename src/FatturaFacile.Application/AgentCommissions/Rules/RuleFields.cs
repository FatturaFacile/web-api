// <copyright file="RuleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// The fields of a commission rule as received; a field that is not sent keeps its value.
/// </summary>
public abstract record RuleFields
{
    /// <summary>Gets the agent profile the rule belongs to.</summary>
    public Optional<Guid?> AgentProfileId { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the product category.</summary>
    public Optional<Guid?> ProductCategoryId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the zone.</summary>
    public Optional<Guid?> ZoneId { get; init; }

    /// <summary>Gets the kind of rule.</summary>
    public Optional<string?> RateType { get; init; }

    /// <summary>Gets the percentage.</summary>
    public Optional<decimal?> Rate { get; init; }

    /// <summary>Gets the fixed amount.</summary>
    public Optional<decimal?> FixedAmount { get; init; }

    /// <summary>Gets the accrual basis.</summary>
    public Optional<string?> AccrualBasis { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>Gets the first day the rule applies.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day the rule applies.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>Gets whether the rule is in force.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the progressive tiers; an empty or null list removes them.</summary>
    public Optional<IReadOnlyList<CommissionTierInput>?> Tiers { get; init; }

    /// <summary>Gets the tiers as bands ordered by their start.</summary>
    /// <returns>The bands; empty when the tiers are not sent.</returns>
    public IReadOnlyList<CommissionTierBand> Bands() =>
    [
        .. (Tiers.Value ?? [])
            .Select(t => new CommissionTierBand(
                Math.Round(t.ThresholdFrom ?? 0m, 2, MidpointRounding.AwayFromZero),
                t.ThresholdTo is null ? null : Math.Round(t.ThresholdTo.Value, 2, MidpointRounding.AwayFromZero),
                Math.Round(t.Rate ?? 0m, 4, MidpointRounding.AwayFromZero)))
            .OrderBy(b => b.From),
    ];

    /// <summary>Copies the sent fields, the tiers excluded, on a rule.</summary>
    /// <param name="rule">The rule.</param>
    public void ApplyTo(CommissionRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        rule.Name = Name.Value ?? rule.Name;
        rule.RateType = RateType.Value ?? rule.RateType;
        rule.Priority = Priority.Value ?? rule.Priority;
        rule.IsActive = IsActive.Value ?? rule.IsActive;
        rule.AgentProfileId = AgentProfileId.HasValue ? AgentProfileId.Value : rule.AgentProfileId;
        rule.ProductCategoryId = ProductCategoryId.HasValue ? ProductCategoryId.Value : rule.ProductCategoryId;
        rule.CustomerId = CustomerId.HasValue ? CustomerId.Value : rule.CustomerId;
        rule.ZoneId = ZoneId.HasValue ? ZoneId.Value : rule.ZoneId;
        rule.AccrualBasis = AccrualBasis.HasValue ? AccrualBasis.Value : rule.AccrualBasis;
        rule.ValidFrom = ValidFrom.HasValue ? ValidFrom.Value : rule.ValidFrom;
        rule.ValidTo = ValidTo.HasValue ? ValidTo.Value : rule.ValidTo;
        rule.Rate = Rate.HasValue ? Math.Round(Rate.Value ?? 0m, 4, MidpointRounding.AwayFromZero) : rule.Rate;
        if (FixedAmount.HasValue)
        {
            rule.FixedAmount = FixedAmount.Value is { } amount ? Math.Round(amount, 2, MidpointRounding.AwayFromZero) : null;
        }
    }
}
