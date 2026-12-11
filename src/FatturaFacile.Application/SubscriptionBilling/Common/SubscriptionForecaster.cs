// <copyright file="SubscriptionForecaster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The forecast of the contracted recurring revenue (Laravel "SubscriptionForecastingService::generateCashForecast"): the net amounts the
/// live subscriptions will invoice per month at their current prices, until their term ends without renewal or their cancellation takes
/// effect. No growth or churn is assumed.
/// </summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="plans">The plans.</param>
/// <param name="items">The subscription lines.</param>
/// <param name="planReader">The plan presenter.</param>
/// <param name="calendar">The calendar of the active company.</param>
public sealed class SubscriptionForecaster(
    IRepository<Subscription> subscriptions,
    IRepository<SubscriptionPlan> plans,
    IRepository<SubscriptionItem> items,
    PlanReader planReader,
    ITenantCalendar calendar)
{
    private const int MaxPeriods = 240;

    /// <summary>Forecasts the amounts to invoice.</summary>
    /// <param name="months">The months, counted from the current one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The forecast.</returns>
    public async Task<SubscriptionForecastDto> ForecastAsync(int months, CancellationToken cancellationToken)
    {
        var count = Math.Max(1, months);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var first = new DateOnly(today.Year, today.Month, 1);
        var horizon = first.AddMonths(count);
        var breakdown = Enumerable.Range(0, count).ToDictionary(i => Key(first.AddMonths(i)), _ => 0m, StringComparer.Ordinal);

        var all = await subscriptions.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var billable = all.Where(s => SubscriptionStatuses.Billable.Contains(s.Status, StringComparer.Ordinal)).ToList();
        var planIds = billable.Select(s => s.PlanId).Distinct().ToArray();
        var planMap = (await plans.ListAsync(p => planIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var tierMap = new Dictionary<Guid, IReadOnlyList<PricingTier>>();
        foreach (var planId in planIds)
        {
            tierMap[planId] = await planReader.TiersOfAsync(planId, cancellationToken).ConfigureAwait(false);
        }

        var subscriptionIds = billable.Select(s => s.Id).ToArray();
        var lines = (await items.ListAsync(i => subscriptionIds.Contains(i.SubscriptionId), cancellationToken).ConfigureAwait(false)).ToLookup(i => i.SubscriptionId);
        foreach (var subscription in billable)
        {
            var plan = planMap[subscription.PlanId];
            var amount = lines[subscription.Id].Sum(i => PricingCalculator.ItemAmount(i, plan, tierMap[plan.Id]));
            var start = subscription.CurrentPeriodStart > today ? subscription.CurrentPeriodStart : today;
            var stop = subscription.CancellationEffectiveDate;
            var termEnd = subscription.AutoRenew ? null : subscription.TermEndDate;
            for (var i = 0; i < MaxPeriods && start < horizon; i++)
            {
                if ((stop is { } end && start >= end) || (termEnd is { } term && start > term))
                {
                    break;
                }

                var key = Key(start);
                if (breakdown.ContainsKey(key))
                {
                    breakdown[key] += amount;
                }

                start = BillingCalendar.NextPeriodStart(subscription.Anchor, start, plan.BillingInterval, plan.IntervalCount, subscription.BillingAlignment);
            }
        }

        var counted = all.Where(s => string.Equals(s.Status, SubscriptionStatuses.Active, StringComparison.Ordinal) || string.Equals(s.Status, SubscriptionStatuses.PastDue, StringComparison.Ordinal)).ToList();
        var rounded = breakdown.ToDictionary(p => p.Key, p => SubscriptionMoney.Round2(p.Value), StringComparer.Ordinal);
        var ordered = rounded.OrderBy(p => p.Key, StringComparer.Ordinal).ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
        return new SubscriptionForecastDto(
            SubscriptionMoney.Round2(counted.Sum(s => s.Mrr)),
            SubscriptionMoney.Round2(counted.Sum(s => s.Arr)),
            months,
            SubscriptionMoney.Round2(ordered.Values.Sum()),
            ordered);
    }

    private static string Key(DateOnly date) => date.ToString("yyyy-MM", CultureInfo.InvariantCulture);
}
