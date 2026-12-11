// <copyright file="SubscriptionContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A subscription loaded with its plan, the tiers of the plan and its lines: what every change of a subscription needs.
/// </summary>
/// <param name="subscription">The subscription.</param>
/// <param name="plan">The plan.</param>
/// <param name="tiers">The tiers of the plan.</param>
/// <param name="items">The lines.</param>
public sealed class SubscriptionContext(Subscription subscription, SubscriptionPlan plan, IReadOnlyList<PricingTier> tiers, IReadOnlyList<SubscriptionItem> items)
{
    /// <summary>Gets the subscription.</summary>
    public Subscription Subscription { get; } = subscription;

    /// <summary>Gets the plan.</summary>
    public SubscriptionPlan Plan { get; private set; } = plan;

    /// <summary>Gets the tiers of the plan.</summary>
    public IReadOnlyList<PricingTier> Tiers { get; private set; } = tiers;

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<SubscriptionItem> Items { get; } = items;

    /// <summary>Gets the plan line, or <see langword="null"/> when the subscription has none.</summary>
    public SubscriptionItem? PlanItem => Items.FirstOrDefault(i => string.Equals(i.ItemType, SubscriptionItemTypes.Plan, StringComparison.Ordinal));

    /// <summary>Gets the recurring amount of one full period of the lines.</summary>
    /// <returns>The amount, to cents.</returns>
    public decimal PeriodAmount() => SubscriptionMoney.Round2(Items.Sum(i => PricingCalculator.ItemAmount(i, Plan, Tiers)));

    /// <summary>Moves the context to another plan.</summary>
    /// <param name="newPlan">The plan.</param>
    /// <param name="newTiers">The tiers of the plan.</param>
    public void UsePlan(SubscriptionPlan newPlan, IReadOnlyList<PricingTier> newTiers)
    {
        Plan = newPlan;
        Tiers = newTiers;
    }

    /// <summary>Recomputes and stores the recurring revenue of the subscription.</summary>
    /// <param name="counted">Whether the subscription counts (a subscription in trial or paused does not).</param>
    /// <returns>The monthly recurring revenue before and after.</returns>
    public (decimal Before, decimal After) RefreshMrr(bool counted = true) =>
        SubscriptionBook.RefreshMrr(Subscription, Items, Plan, Tiers, counted);
}
