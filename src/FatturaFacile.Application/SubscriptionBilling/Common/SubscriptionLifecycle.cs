// <copyright file="SubscriptionLifecycle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The status changes of a subscription (Laravel "RenewalService" and the pause of "SubscriptionLifecycleService"): the pause and its end,
/// the end of the trial, the renewal or expiration of the term and the closing of a cancelled subscription. Each change recomputes the
/// recurring revenue, appends a version and records an event on the timeline of the subscription. The caller saves.
/// </summary>
/// <param name="book">The books of the subscriptions.</param>
/// <param name="events">The document timeline.</param>
/// <param name="calendar">The calendar of the active company.</param>
public sealed class SubscriptionLifecycle(SubscriptionBook book, IDocumentEventRecorder events, ITenantCalendar calendar)
{
    /// <summary>
    /// Checks that a subscription is in one of the statuses an action needs.
    /// </summary>
    /// <param name="subscription">The subscription.</param>
    /// <param name="allowed">The statuses that allow the action.</param>
    /// <param name="action">The action, for the error.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The subscription cannot take the action in its status.</exception>
    public static void RequireStatus(Subscription subscription, IReadOnlyCollection<string> allowed, string action)
    {
        ArgumentNullException.ThrowIfNull(subscription);
        ArgumentNullException.ThrowIfNull(allowed);
        if (!allowed.Contains(subscription.Status, StringComparer.Ordinal))
        {
            throw SubscriptionBillingErrors.InvalidTransition(subscription.Status, action);
        }
    }

    /// <summary>Pauses a live subscription: it is not billed until it resumes, by itself on a day or when reactivated.</summary>
    /// <param name="context">The subscription.</param>
    /// <param name="reason">Why.</param>
    /// <param name="resumeOn">The day the pause ends, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    public Task PauseAsync(SubscriptionContext context, string reason, DateOnly? resumeOn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(reason);
        return RunAsync();

        async Task RunAsync()
        {
            RequireStatus(context.Subscription, [SubscriptionStatuses.Active, SubscriptionStatuses.Trialing, SubscriptionStatuses.PastDue], "pause");
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            context.Subscription.Pause(await calendar.NowAsync(cancellationToken).ConfigureAwait(false), reason, resumeOn);
            var (before, after) = context.RefreshMrr(counted: false);
            await book.AppendVersionAsync(context.Subscription, today, SubscriptionChangeTypes.Pause, before, after, reason, cancellationToken).ConfigureAwait(false);
            await events.RecordAsync(DocumentTypes.Subscription, context.Subscription.Id, "paused", Payload("reason", reason), cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Ends the pause of a subscription: the periods that ended during the pause are skipped, not billed.</summary>
    /// <param name="context">The subscription.</param>
    /// <param name="date">The day it resumes.</param>
    /// <param name="reason">Why.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    public Task ResumeAsync(SubscriptionContext context, DateOnly date, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(reason);
        return RunAsync();

        async Task RunAsync()
        {
            var subscription = context.Subscription;
            var start = subscription.CurrentPeriodStart;
            while (subscription.CurrentPeriodEnd < date)
            {
                var next = BillingCalendar.NextPeriodStart(subscription.Anchor, start, context.Plan.BillingInterval, context.Plan.IntervalCount, subscription.BillingAlignment);
                var (_, end) = BillingCalendar.Period(subscription.Anchor, next, context.Plan.BillingInterval, context.Plan.IntervalCount, subscription.BillingAlignment);
                subscription.MovePeriod(next, end);
                start = next;
            }

            subscription.Resume();
            var (before, after) = context.RefreshMrr();
            await book.AppendVersionAsync(subscription, date, SubscriptionChangeTypes.Resume, before, after, reason, cancellationToken).ConfigureAwait(false);
            await events.RecordAsync(DocumentTypes.Subscription, subscription.Id, "resumed", payload: null, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Closes a subscription, cancelled or expired: no more billing, recurring revenue to zero.</summary>
    /// <param name="context">The subscription.</param>
    /// <param name="status">The closing status: cancelled or expired.</param>
    /// <param name="effectiveDate">The day it ended.</param>
    /// <param name="reason">Why.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    public Task CloseAsync(SubscriptionContext context, string status, DateOnly effectiveDate, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(reason);
        return RunAsync();

        async Task RunAsync()
        {
            var expired = string.Equals(status, SubscriptionStatuses.Expired, StringComparison.Ordinal);
            context.Subscription.Close(status, effectiveDate, await calendar.NowAsync(cancellationToken).ConfigureAwait(false));
            var (before, after) = context.RefreshMrr(counted: false);
            await book.AppendVersionAsync(context.Subscription, effectiveDate, expired ? SubscriptionChangeTypes.Expiration : SubscriptionChangeTypes.Cancellation, before, after, reason, cancellationToken).ConfigureAwait(false);
            await events.RecordAsync(DocumentTypes.Subscription, context.Subscription.Id, expired ? "expired" : "cancelled", Payload("effective_date", Format(effectiveDate)), cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Converts a trialing subscription to active once its trial is over.</summary>
    /// <param name="context">The subscription.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    public Task ConvertTrialAsync(SubscriptionContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return RunAsync();

        async Task RunAsync()
        {
            var subscription = context.Subscription;
            subscription.SetStatus(SubscriptionStatuses.Active);
            var (before, after) = context.RefreshMrr();
            var effective = subscription.TrialEndDate?.AddDays(1) ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            await book.AppendVersionAsync(subscription, effective, SubscriptionChangeTypes.TrialConversion, before, after, "Trial ended", cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Applies the transitions due on a day, in order: the end of a pause, the effective cancellation, the end of the term (renewal or
    /// expiration) and the conversion of a trial.
    /// </summary>
    /// <param name="context">The subscription.</param>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    public Task ApplyDueTransitionsAsync(SubscriptionContext context, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return RunAsync();

        async Task RunAsync()
        {
            var subscription = context.Subscription;
            if (string.Equals(subscription.Status, SubscriptionStatuses.Paused, StringComparison.Ordinal) && subscription.ResumeOn is { } resumeOn && resumeOn <= date)
            {
                await ResumeAsync(context, date, "Scheduled end of the pause", cancellationToken).ConfigureAwait(false);
            }

            if (subscription.IsCancelled)
            {
                return;
            }

            if (subscription.CancellationEffectiveDate is { } effective && effective <= date && subscription.CurrentPeriodStart >= effective)
            {
                await CloseAsync(context, SubscriptionStatuses.Cancelled, effective, subscription.CancellationReason ?? "Cancellation effective", cancellationToken).ConfigureAwait(false);
                return;
            }

            if (subscription.TermEndDate is { } termEnd && termEnd < date && subscription.CurrentPeriodStart > termEnd)
            {
                await AutoRenewAsync(context, cancellationToken).ConfigureAwait(false);
                if (subscription.IsCancelled)
                {
                    return;
                }
            }

            if (string.Equals(subscription.Status, SubscriptionStatuses.Trialing, StringComparison.Ordinal) && subscription.TrialEndDate is { } trialEnd && trialEnd < date)
            {
                await ConvertTrialAsync(context, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private static Dictionary<string, object?> Payload(string key, string value) => new(StringComparer.Ordinal) { [key] = value };

    private static string Format(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task AutoRenewAsync(SubscriptionContext context, CancellationToken cancellationToken)
    {
        var subscription = context.Subscription;
        if (subscription.TermEndDate is not { } termEnd)
        {
            return;
        }

        var newTermStart = termEnd.AddDays(1);
        if (subscription.CancellationEffectiveDate is { } effective && effective <= newTermStart)
        {
            await CloseAsync(context, SubscriptionStatuses.Cancelled, effective, subscription.CancellationReason ?? "Cancelled at the end of the term", cancellationToken).ConfigureAwait(false);
            return;
        }

        if (!subscription.AutoRenew)
        {
            await CloseAsync(context, SubscriptionStatuses.Expired, newTermStart, "Term ended without renewal", cancellationToken).ConfigureAwait(false);
            return;
        }

        var months = Math.Max(1, subscription.ContractTermMonths);
        var newTermEnd = newTermStart.AddMonths(months).AddDays(-1);
        var increase = subscription.RenewalPriceIncreasePercent ?? context.Plan.RenewalPriceIncreasePercent;
        if (increase > 0m)
        {
            var multiplier = 1m + SubscriptionMoney.Divide(increase, 100m);
            foreach (var item in context.Items)
            {
                item.SetPriceFactor(item.PriceFactor * multiplier);
            }
        }

        subscription.ExtendTerm(newTermEnd);
        var (before, after) = context.RefreshMrr(!string.Equals(subscription.Status, SubscriptionStatuses.Trialing, StringComparison.Ordinal));
        var reason = increase > 0m
            ? $"Automatic renewal with a {SubscriptionMoney.Round(increase, 4).ToString(CultureInfo.InvariantCulture)}% price increase"
            : "Automatic renewal";
        await book.AppendVersionAsync(subscription, newTermStart, SubscriptionChangeTypes.Renewal, before, after, reason, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(DocumentTypes.Subscription, subscription.Id, "renewed", Payload("end_date", Format(newTermEnd)), cancellationToken).ConfigureAwait(false);
    }
}
