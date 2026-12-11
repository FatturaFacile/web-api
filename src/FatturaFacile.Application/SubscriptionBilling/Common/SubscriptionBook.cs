// <copyright file="SubscriptionBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The books of a subscription (Laravel "SubscriptionHistory"): its monthly recurring revenue from its lines and the versions that
/// record every change.
/// </summary>
/// <param name="versions">The subscription versions.</param>
/// <param name="tenants">The active company.</param>
/// <param name="currentUser">The signed-in user.</param>
public sealed class SubscriptionBook(IRepository<SubscriptionVersion> versions, ITenantProvider tenants, ICurrentUserService currentUser)
{
    private static readonly JsonSerializerOptions SnapshotOptions = new(JsonSerializerDefaults.Web);

    /// <summary>Gets the monthly recurring revenue of the lines of a subscription (usage excluded).</summary>
    /// <param name="items">The lines.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="tiers">The tiers of the plan.</param>
    /// <returns>The monthly recurring revenue, to cents.</returns>
    public static decimal CurrentMrr(IReadOnlyList<SubscriptionItem> items, SubscriptionPlan plan, IReadOnlyList<PricingTier> tiers)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(plan);
        var period = items.Sum(item => PricingCalculator.ItemAmount(item, plan, tiers));
        return PricingCalculator.Monthly(period, plan.BillingInterval, plan.IntervalCount);
    }

    /// <summary>Recomputes and stores the recurring revenue of a subscription.</summary>
    /// <param name="subscription">The subscription.</param>
    /// <param name="items">The lines.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="tiers">The tiers of the plan.</param>
    /// <param name="counted">Whether the subscription counts (a subscription in trial does not).</param>
    /// <returns>The monthly recurring revenue before and after.</returns>
    public static (decimal Before, decimal After) RefreshMrr(Subscription subscription, IReadOnlyList<SubscriptionItem> items, SubscriptionPlan plan, IReadOnlyList<PricingTier> tiers, bool counted)
    {
        ArgumentNullException.ThrowIfNull(subscription);
        var before = subscription.Mrr;
        subscription.SetRecurringRevenue(counted ? CurrentMrr(items, plan, tiers) : 0m);
        return (before, subscription.Mrr);
    }

    /// <summary>Appends a version: the snapshot of the subscription after a change.</summary>
    /// <param name="subscription">The subscription.</param>
    /// <param name="effectiveDate">The day the change takes effect.</param>
    /// <param name="changeType">The kind of change, see <see cref="SubscriptionChangeTypes"/>.</param>
    /// <param name="mrrBefore">The monthly recurring revenue before.</param>
    /// <param name="mrrAfter">The monthly recurring revenue after.</param>
    /// <param name="reason">Why the subscription changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the version is added to the unit of work.</returns>
    public Task AppendVersionAsync(Subscription subscription, DateOnly effectiveDate, string changeType, decimal mrrBefore, decimal mrrAfter, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(subscription);
        return AppendVersionCoreAsync(subscription, new VersionEntry(effectiveDate, changeType, mrrBefore, mrrAfter, reason), cancellationToken);
    }

    /// <summary>Appends a version with a proration and the documents of the change.</summary>
    /// <param name="subscription">The subscription.</param>
    /// <param name="entry">The change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the version is added to the unit of work.</returns>
    public Task AppendVersionAsync(Subscription subscription, VersionEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(subscription);
        ArgumentNullException.ThrowIfNull(entry);
        return AppendVersionCoreAsync(subscription, entry, cancellationToken);
    }

    private static string Snapshot(Subscription subscription, IReadOnlyDictionary<string, string>? extra)
    {
        var node = JsonSerializer.SerializeToNode(subscription, SnapshotOptions)!.AsObject();
        foreach (var (key, value) in extra ?? new Dictionary<string, string>(StringComparer.Ordinal))
        {
            node[key] = value;
        }

        return node.ToJsonString(SnapshotOptions);
    }

    private async Task AppendVersionCoreAsync(Subscription subscription, VersionEntry entry, CancellationToken cancellationToken)
    {
        var latest = (await versions.ListAsync(v => v.SubscriptionId == subscription.Id, cancellationToken).ConfigureAwait(false))
            .Select(v => v.VersionNumber)
            .DefaultIfEmpty(0)
            .Max();
        var version = new SubscriptionVersion(subscription.Id, latest + 1, entry.EffectiveDate, entry.ChangeType, entry.MrrBefore, entry.MrrAfter, Snapshot(subscription, entry.Extra));
        version.RecordProration(entry.Proration);
        version.Annotate(entry.Reason, currentUser.UserId);
        version.AssignTenant(tenants.TenantId);
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
    }
}
