// <copyright file="PlanReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// Presents plans with their price tiers and features.
/// </summary>
/// <param name="tiers">The price tiers.</param>
/// <param name="features">The features.</param>
public sealed class PlanReader(IRepository<PricingTier> tiers, IRepository<PlanFeature> features)
{
    /// <summary>Presents a plan without its tiers and features.</summary>
    /// <param name="plan">The plan.</param>
    /// <returns>The plan as the API shows it, with empty tiers and features.</returns>
    public static PlanDto Present(SubscriptionPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return Present(plan, [], []);
    }

    /// <summary>Presents plans, loading their tiers and features in two queries.</summary>
    /// <param name="plans">The plans.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plans as the API shows them, in the same order.</returns>
    public Task<IReadOnlyList<PlanDto>> PresentAsync(IReadOnlyList<SubscriptionPlan> plans, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plans);
        return PresentCoreAsync(plans, cancellationToken);
    }

    /// <summary>Loads the tiers of a plan in ladder order.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tiers.</returns>
    public async Task<IReadOnlyList<PricingTier>> TiersOfAsync(Guid planId, CancellationToken cancellationToken)
    {
        var found = await tiers.ListAsync(t => t.PlanId == planId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(t => t.TierNumber)];
    }

    private static PlanDto Present(SubscriptionPlan plan, IReadOnlyList<PricingTier> planTiers, IReadOnlyList<PlanFeature> planFeatures) =>
        new(
            plan.Id,
            plan.TenantId,
            plan.PlanCode,
            plan.Name,
            plan.Description,
            plan.BillingInterval,
            plan.IntervalCount,
            plan.BillingAlignment,
            plan.PricingModel,
            plan.Currency,
            plan.SetupFee,
            plan.BasePrice,
            plan.TaxRate,
            plan.TrialPeriodDays,
            plan.RenewalPriceIncreasePercent,
            plan.RevenueAccountId,
            plan.DeferredRevenueAccountId,
            plan.IsActive,
            [.. planTiers.Select(t => new PlanTierDto(t.TierNumber, t.FromQuantity, t.ToQuantity, t.UnitPrice, t.FlatFee))],
            [.. planFeatures.Select(f => new PlanFeatureDto(f.FeatureCode, f.Name, f.MetricType, f.IncludedQuantity, f.OverageUnitPrice))],
            plan.CreatedAt);

    private async Task<IReadOnlyList<PlanDto>> PresentCoreAsync(IReadOnlyList<SubscriptionPlan> plans, CancellationToken cancellationToken)
    {
        if (plans.Count == 0)
        {
            return [];
        }

        var ids = plans.Select(p => p.Id).ToArray();
        var allTiers = await tiers.ListAsync(t => ids.Contains(t.PlanId), cancellationToken).ConfigureAwait(false);
        var allFeatures = await features.ListAsync(f => ids.Contains(f.PlanId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. plans.Select(plan => Present(
                plan,
                [.. allTiers.Where(t => t.PlanId == plan.Id).OrderBy(t => t.TierNumber)],
                [.. allFeatures.Where(f => f.PlanId == plan.Id).OrderBy(f => f.FeatureCode, StringComparer.Ordinal)])),
        ];
    }
}
