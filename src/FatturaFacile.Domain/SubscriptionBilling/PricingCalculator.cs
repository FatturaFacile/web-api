// <copyright file="PricingCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The recurring amounts of the subscription plans (Laravel "PricingCalculator"): a flat fee, a price per unit, graduated tiers
/// (each unit at the price of its tier plus the flat fee of every tier reached) or volume tiers (every unit at the price of the tier
/// the whole quantity falls in); the metered and hybrid models bill the base price per period.
/// </summary>
public static class PricingCalculator
{
    /// <summary>Gets the recurring amount of one full period of a plan for a quantity, before any discount.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="tiers">The tiers of the plan.</param>
    /// <param name="quantity">The quantity (seats).</param>
    /// <returns>The amount, to cents.</returns>
    public static decimal RecurringAmount(SubscriptionPlan plan, IReadOnlyList<PricingTier> tiers, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(tiers);
        var units = Math.Max(0m, quantity);
        var amount = plan.PricingModel switch
        {
            PricingModels.PerUnit or PricingModels.PerSeat => plan.BasePrice * units,
            PricingModels.Tiered => Graduated(tiers, units),
            PricingModels.Volume => Volume(tiers, units),
            _ => plan.BasePrice,
        };
        return SubscriptionMoney.Round2(amount);
    }

    /// <summary>
    /// Gets the recurring amount of a line for one full period: the plan price for the plan line, the quantity times the unit price for
    /// the other lines, less the discount, times the price factor of the renewals. A usage meter is billed in arrears and is worth zero.
    /// </summary>
    /// <param name="item">The line.</param>
    /// <param name="plan">The plan of the subscription.</param>
    /// <param name="tiers">The tiers of the plan.</param>
    /// <param name="quantity">The quantity to price instead of the quantity of the line, to simulate a change.</param>
    /// <param name="priceFactor">The price factor to apply instead of the one of the line, to simulate an indexation.</param>
    /// <returns>The amount, to cents.</returns>
    public static decimal ItemAmount(SubscriptionItem item, SubscriptionPlan plan, IReadOnlyList<PricingTier> tiers, decimal? quantity = null, decimal? priceFactor = null)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (string.Equals(item.ItemType, SubscriptionItemTypes.UsageMeter, StringComparison.Ordinal))
        {
            return 0m;
        }

        var gross = string.Equals(item.ItemType, SubscriptionItemTypes.Plan, StringComparison.Ordinal)
            ? RecurringAmount(plan, tiers, quantity ?? item.Quantity)
            : (quantity ?? item.Quantity) * item.UnitPrice;
        var net = gross * (1m - (item.DiscountPercentage / 100m));
        var applied = priceFactor ?? item.PriceFactor;
        var factor = applied == 0m ? 1m : applied;
        return SubscriptionMoney.Round2(net * factor);
    }

    /// <summary>
    /// Rates the consumption of a metered metric in one period: the included allowance of the plan feature is free. A metered or hybrid
    /// plan with tiers rates the rest through its graduated tiers; otherwise the rest is charged at the overage unit price of the
    /// feature, or at the unit price of the line when the feature has none.
    /// </summary>
    /// <param name="plan">The plan.</param>
    /// <param name="tiers">The tiers of the plan.</param>
    /// <param name="feature">The feature of the metric, or <see langword="null"/>.</param>
    /// <param name="consumed">The quantity consumed.</param>
    /// <param name="fallbackUnitPrice">The unit price of the line.</param>
    /// <returns>The allowance, the quantity billed, the unit price and the amount.</returns>
    public static (decimal Included, decimal Billable, decimal UnitPrice, decimal Amount) RateUsage(SubscriptionPlan plan, IReadOnlyList<PricingTier> tiers, PlanFeature? feature, decimal consumed, decimal fallbackUnitPrice)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(tiers);
        var included = feature?.IncludedQuantity ?? 0m;
        var billable = Math.Max(0m, consumed - included);
        var featureHasPrice = feature?.OverageUnitPrice > 0m;
        var tiered = (string.Equals(plan.PricingModel, PricingModels.Metered, StringComparison.Ordinal) || string.Equals(plan.PricingModel, PricingModels.Hybrid, StringComparison.Ordinal))
            && tiers.Count > 0
            && !featureHasPrice;
        if (tiered)
        {
            var graduated = SubscriptionMoney.Round2(Graduated(tiers, billable));
            return (SubscriptionMoney.Round4(included), SubscriptionMoney.Round4(billable), billable == 0m ? 0m : SubscriptionMoney.Round4(graduated / billable), graduated);
        }

        var unitPrice = featureHasPrice ? feature!.OverageUnitPrice : fallbackUnitPrice;
        return (SubscriptionMoney.Round4(included), SubscriptionMoney.Round4(billable), SubscriptionMoney.Round4(unitPrice), SubscriptionMoney.Round2(billable * unitPrice));
    }

    /// <summary>Gets the monthly recurring revenue of a full-period amount.</summary>
    /// <param name="periodAmount">The amount of one billing period.</param>
    /// <param name="interval">The billing interval.</param>
    /// <param name="count">The number of intervals in a period.</param>
    /// <returns>The amount per month, to cents.</returns>
    public static decimal Monthly(decimal periodAmount, string interval, int count) =>
        SubscriptionMoney.Round2(periodAmount / BillingCalendar.MrrDivisor(interval, count));

    /// <summary>
    /// Checks a ladder of tiers: it starts at 0, the tiers follow each other without gaps or overlaps, and only the last one may be
    /// open-ended.
    /// </summary>
    /// <param name="tiers">The tiers as sent: first quantity and last quantity.</param>
    /// <returns>The error message, or <see langword="null"/> when the ladder is valid.</returns>
    public static string? TierLadderError(IReadOnlyList<(decimal From, decimal? To)> tiers)
    {
        ArgumentNullException.ThrowIfNull(tiers);
        var ordered = tiers.OrderBy(t => t.From).ToList();
        var expectedFrom = 0m;
        for (var index = 0; index < ordered.Count; index++)
        {
            var (from, to) = ordered[index];
            if (from != expectedFrom)
            {
                return "The pricing tiers must start at 0 and follow each other without gaps or overlaps.";
            }

            if (to is not { } end)
            {
                if (index != ordered.Count - 1)
                {
                    return "Only the last pricing tier may be open-ended.";
                }

                continue;
            }

            if (end <= from)
            {
                return "Each pricing tier must end above its start.";
            }

            expectedFrom = end;
        }

        return null;
    }

    private static decimal Graduated(IReadOnlyList<PricingTier> tiers, decimal quantity)
    {
        var total = 0m;
        foreach (var tier in tiers.OrderBy(t => t.FromQuantity))
        {
            if (quantity <= tier.FromQuantity)
            {
                break;
            }

            var upper = tier.ToQuantity is { } to ? Math.Min(quantity, to) : quantity;
            total += ((upper - tier.FromQuantity) * tier.UnitPrice) + tier.FlatFee;
        }

        return total;
    }

    private static decimal Volume(IReadOnlyList<PricingTier> tiers, decimal quantity)
    {
        if (quantity == 0m)
        {
            return 0m;
        }

        foreach (var tier in tiers.OrderBy(t => t.FromQuantity))
        {
            if (quantity > tier.FromQuantity && (tier.ToQuantity is null || quantity <= tier.ToQuantity))
            {
                return (quantity * tier.UnitPrice) + tier.FlatFee;
            }
        }

        return 0m;
    }
}
