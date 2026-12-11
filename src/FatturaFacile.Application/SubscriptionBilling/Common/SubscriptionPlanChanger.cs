// <copyright file="SubscriptionPlanChanger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The plan and quantity changes of a subscription (Laravel "SubscriptionLifecycleService::upgradeSubscription",
/// "downgradeSubscription" and "changeQuantity"): the change takes effect on a day, is prorated against the billed period and recorded
/// in a version. The caller saves.
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="proration">The pro rata changes.</param>
/// <param name="calendar">The calendar of the active company.</param>
public sealed class SubscriptionPlanChanger(SubscriptionLoader loader, SubscriptionProration proration, ITenantCalendar calendar)
{
    private static readonly string[] ChangeableStatuses = [SubscriptionStatuses.Active, SubscriptionStatuses.Trialing, SubscriptionStatuses.PastDue, SubscriptionStatuses.Paused];

    /// <summary>Moves a subscription to a plan costing more (an upgrade) or less (a downgrade) per period.</summary>
    /// <param name="context">The subscription.</param>
    /// <param name="newPlanId">The new plan.</param>
    /// <param name="quantity">The quantity after the change, or <see langword="null"/> to keep it.</param>
    /// <param name="change">The kind of change: upgrade or downgrade.</param>
    /// <param name="effectiveDate">The day the change takes effect, or <see langword="null"/> for today.</param>
    /// <param name="reason">Why, or <see langword="null"/> for the standard reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The change is refused.</exception>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The plan does not exist.</exception>
    public Task ChangePlanAsync(SubscriptionContext context, Guid newPlanId, decimal? quantity, string change, DateOnly? effectiveDate, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(change);
        return RunAsync();

        async Task RunAsync()
        {
            AssertChangeable(context.Subscription);
            var (newPlan, newTiers) = await loader.LoadPlanAsync(newPlanId, cancellationToken).ConfigureAwait(false);
            if (!newPlan.IsActive)
            {
                throw SubscriptionBillingErrors.PlanNotFound();
            }

            var current = context.Plan;
            if (!string.Equals(newPlan.Currency, context.Subscription.Currency, StringComparison.Ordinal)
                || !string.Equals(newPlan.BillingInterval, current.BillingInterval, StringComparison.Ordinal)
                || newPlan.IntervalCount != current.IntervalCount)
            {
                throw SubscriptionBillingErrors.PlanMismatch();
            }

            var effective = effectiveDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            var preview = await proration.CalculateAsync(context, newPlan, newTiers, effective, quantity, cancellationToken).ConfigureAwait(false);
            var direction = preview.NewPeriodAmount.CompareTo(preview.CurrentPeriodAmount);
            if (string.Equals(change, SubscriptionChangeTypes.Upgrade, StringComparison.Ordinal) && direction < 0)
            {
                throw SubscriptionBillingErrors.UseDowngrade();
            }

            if (string.Equals(change, SubscriptionChangeTypes.Downgrade, StringComparison.Ordinal) && direction > 0)
            {
                throw SubscriptionBillingErrors.UseUpgrade();
            }

            var figures = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["plan_before"] = current.Id.ToString("D", System.Globalization.CultureInfo.InvariantCulture),
                ["plan_after"] = newPlan.Id.ToString("D", System.Globalization.CultureInfo.InvariantCulture),
            };
            await proration.ApplyChangeAsync(
                context,
                () =>
                {
                    context.Subscription.ChangePlan(newPlan.Id);
                    context.UsePlan(newPlan, newTiers);
                    foreach (var item in context.Items.Where(i => string.Equals(i.ItemType, SubscriptionItemTypes.Plan, StringComparison.Ordinal)))
                    {
                        item.Reprice(newPlan.Id, newPlan.Name, newPlan.BasePrice, quantity);
                    }
                },
                change,
                effective,
                reason ?? $"Plan {change} to {newPlan.Name}",
                figures,
                cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Changes the quantity (seats) of the plan line, prorated from a day.</summary>
    /// <param name="context">The subscription.</param>
    /// <param name="quantity">The quantity after the change.</param>
    /// <param name="effectiveDate">The day the change takes effect, or <see langword="null"/> for today.</param>
    /// <param name="reason">Why, or <see langword="null"/> for the standard reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The change is refused.</exception>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The plan does not exist.</exception>
    public Task ChangeQuantityAsync(SubscriptionContext context, decimal quantity, DateOnly? effectiveDate, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return RunAsync();

        async Task RunAsync()
        {
            AssertChangeable(context.Subscription);
            var planItem = context.PlanItem ?? throw SubscriptionBillingErrors.NoQuantityItem();
            var oldQuantity = SubscriptionMoney.Round4(planItem.Quantity);
            var newQuantity = SubscriptionMoney.Round4(quantity);
            var change = newQuantity >= oldQuantity ? SubscriptionChangeTypes.QuantityIncrease : SubscriptionChangeTypes.QuantityDecrease;
            var effective = effectiveDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            var figures = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["quantity_before"] = oldQuantity.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["quantity_after"] = newQuantity.ToString(System.Globalization.CultureInfo.InvariantCulture),
            };
            await proration.ApplyChangeAsync(
                context,
                () => planItem.ChangeQuantity(newQuantity),
                change,
                effective,
                reason ?? string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Quantity {oldQuantity} -> {newQuantity}"),
                figures,
                cancellationToken).ConfigureAwait(false);
        }
    }

    private static void AssertChangeable(Subscription subscription)
    {
        if (subscription.IsLocked)
        {
            throw SubscriptionBillingErrors.PendingApproval();
        }

        SubscriptionLifecycle.RequireStatus(subscription, ChangeableStatuses, "change");
    }
}
