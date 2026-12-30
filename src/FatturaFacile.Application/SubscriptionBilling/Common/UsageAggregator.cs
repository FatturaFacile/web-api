// <copyright file="UsageAggregator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// Aggregates and rates the usage of a metered line in a billing period (Laravel "UsageBillingService::aggregateUsage"): the usage
/// records of the period are summed, the allowance of the plan feature is free and the rest is rated with the plan. A billed
/// aggregation is returned unchanged. The caller saves.
/// </summary>
/// <param name="events">The usage records.</param>
/// <param name="aggregations">The aggregations.</param>
/// <param name="features">The features of the plans.</param>
/// <param name="calendar">The calendar of the active company.</param>
public sealed class UsageAggregator(
    IRepository<UsageEvent> events,
    IRepository<UsageAggregation> aggregations,
    IRepository<PlanFeature> features,
    ITenantCalendar calendar)
{
    /// <summary>Gets a value indicating whether a line is metered: a usage meter, or a line with a metric.</summary>
    /// <param name="item">The line.</param>
    /// <returns><see langword="true"/> for a metered line.</returns>
    public static bool IsMetered(SubscriptionItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.MetricId is not null || string.Equals(item.ItemType, SubscriptionItemTypes.UsageMeter, StringComparison.Ordinal);
    }

    /// <summary>Gets the aggregations of lines that no invoice billed yet and that end before a day, oldest first.</summary>
    /// <param name="itemIds">The metered lines.</param>
    /// <param name="fresh">The aggregations made in this unit of work, which the database does not know yet.</param>
    /// <param name="before">The first day of the period being billed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The aggregations to bill.</returns>
    public Task<IReadOnlyList<UsageAggregation>> PendingAsync(IReadOnlyList<Guid> itemIds, IEnumerable<UsageAggregation> fresh, DateOnly before, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(itemIds);
        ArgumentNullException.ThrowIfNull(fresh);
        return LoadPendingAsync([.. itemIds], fresh, before, cancellationToken);
    }

    /// <summary>Aggregates the usage of a line in a period.</summary>
    /// <param name="context">The subscription.</param>
    /// <param name="item">The metered line.</param>
    /// <param name="start">The first day of the period.</param>
    /// <param name="end">The last day of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The aggregation, tracked.</returns>
    public Task<UsageAggregation> AggregateAsync(SubscriptionContext context, SubscriptionItem item, DateOnly start, DateOnly end, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(item);
        return RunAsync();

        async Task<UsageAggregation> RunAsync()
        {
            var existing = (await aggregations.ListAsync(a => a.SubscriptionItemId == item.Id && a.PeriodStart == start && a.PeriodEnd == end, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            if (existing is { IsBilled: true })
            {
                return existing;
            }

            // Lists are not tracked: the stored aggregation is read again to be rated
            var aggregation = existing is null ? null : await aggregations.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);

            var from = start.ToDateTime(TimeOnly.MinValue);
            var until = end.AddDays(1).ToDateTime(TimeOnly.MinValue);
            var records = await events.ListAsync(e => e.SubscriptionItemId == item.Id && e.EventTimestamp >= from && e.EventTimestamp < until, cancellationToken).ConfigureAwait(false);
            var consumed = SubscriptionMoney.Round4(records.Sum(e => e.Quantity));
            var code = records.OrderBy(e => e.EventTimestamp).Select(e => e.MetricCode).FirstOrDefault();
            var planFeatures = code is null ? [] : await features.ListAsync(f => f.PlanId == context.Plan.Id, cancellationToken).ConfigureAwait(false);
            var feature = planFeatures.FirstOrDefault(f => string.Equals(f.FeatureCode, code, StringComparison.Ordinal));
            var (included, billable, unitPrice, amount) = PricingCalculator.RateUsage(context.Plan, context.Tiers, feature, consumed, item.UnitPrice);
            if (aggregation is null)
            {
                aggregation = new UsageAggregation(item.Id, start, end);
                await aggregations.AddAsync(aggregation, cancellationToken).ConfigureAwait(false);
            }

            aggregation.Rate(consumed, included, billable, unitPrice, amount);
            var now = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
            foreach (var record in records)
            {
                record.MarkProcessed(now);
                events.Update(record);
            }

            return aggregation;
        }
    }

    private async Task<IReadOnlyList<UsageAggregation>> LoadPendingAsync(Guid[] ids, IEnumerable<UsageAggregation> fresh, DateOnly before, CancellationToken cancellationToken)
    {
        var stored = await aggregations.ListAsync(a => ids.Contains(a.SubscriptionItemId) && !a.IsBilled && a.PeriodEnd < before, cancellationToken).ConfigureAwait(false);
        var tracked = new List<UsageAggregation>(stored.Count);
        foreach (var aggregation in stored)
        {
            // Billing marks them, so they are tracked
            tracked.Add((await aggregations.GetByIdAsync(aggregation.Id, cancellationToken).ConfigureAwait(false))!);
        }

        return [.. tracked.Concat(fresh).Where(a => !a.IsBilled && a.PeriodEnd < before).DistinctBy(a => a.Id).OrderBy(a => a.PeriodStart)];
    }
}
