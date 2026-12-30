// <copyright file="SubscriptionLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// Loads a subscription of the company with its plan, tiers and lines.
/// </summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="plans">The plans.</param>
/// <param name="items">The subscription lines.</param>
/// <param name="planReader">The plan presenter.</param>
public sealed class SubscriptionLoader(
    IRepository<Subscription> subscriptions,
    IRepository<SubscriptionPlan> plans,
    IRepository<SubscriptionItem> items,
    PlanReader planReader)
{
    /// <summary>Loads a subscription.</summary>
    /// <param name="subscriptionId">The subscription.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The subscription with its plan, tiers and lines.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The subscription does not exist in the company.</exception>
    public async Task<SubscriptionContext> LoadAsync(Guid subscriptionId, CancellationToken cancellationToken)
    {
        var subscription = await subscriptions.GetByIdAsync(subscriptionId, cancellationToken).ConfigureAwait(false)
            ?? throw SubscriptionBillingErrors.SubscriptionNotFound();
        var plan = (await plans.GetByIdAsync(subscription.PlanId, cancellationToken).ConfigureAwait(false))!;
        var tiers = await planReader.TiersOfAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        var listed = await items.ListAsync(i => i.SubscriptionId == subscription.Id, cancellationToken).ConfigureAwait(false);

        // Lists are not tracked, and the changes of a subscription rewrite its lines
        var lines = new List<SubscriptionItem>(listed.Count);
        foreach (var line in listed)
        {
            lines.Add((await items.GetByIdAsync(line.Id, cancellationToken).ConfigureAwait(false))!);
        }

        return new SubscriptionContext(subscription, plan, tiers, [.. lines.OrderBy(i => i.CreatedAt).ThenBy(i => i.Id)]);
    }

    /// <summary>Loads an available plan of the company with its tiers.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan and its tiers.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The plan does not exist in the company.</exception>
    public async Task<(SubscriptionPlan Plan, IReadOnlyList<PricingTier> Tiers)> LoadPlanAsync(Guid planId, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(planId, cancellationToken).ConfigureAwait(false) ?? throw SubscriptionBillingErrors.PlanNotFound();
        return (plan, await planReader.TiersOfAsync(plan.Id, cancellationToken).ConfigureAwait(false));
    }
}
