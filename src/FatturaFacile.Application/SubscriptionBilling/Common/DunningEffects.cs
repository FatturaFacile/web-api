// <copyright file="DunningEffects.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// What the dunning does to the subscription of an overdue invoice (Laravel "DunningService::escalate" and "resolvePaid"): it suspends it
/// at level 3, cancels it for non-payment at level 4 and gives it back its active status once the overdue invoices are paid. Each change
/// recomputes the recurring revenue and appends a version. The caller saves.
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="lifecycle">The status changes of a subscription.</param>
/// <param name="book">The books of the subscriptions.</param>
public sealed class DunningEffects(SubscriptionLoader loader, SubscriptionLifecycle lifecycle, SubscriptionBook book)
{
    /// <summary>The level of the suspension.</summary>
    public const int SuspensionLevel = 3;

    /// <summary>The level of the cancellation for non-payment.</summary>
    public const int TerminationLevel = 4;

    /// <summary>Gives a past due or suspended subscription its active status back.</summary>
    /// <param name="subscriptionId">The subscription.</param>
    /// <param name="today">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    public async Task RestoreAsync(Guid subscriptionId, DateOnly today, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(subscriptionId, cancellationToken).ConfigureAwait(false);
        var subscription = context.Subscription;
        if (!string.Equals(subscription.Status, SubscriptionStatuses.PastDue, StringComparison.Ordinal) && !string.Equals(subscription.Status, SubscriptionStatuses.Suspended, StringComparison.Ordinal))
        {
            return;
        }

        subscription.SetStatus(SubscriptionStatuses.Active);
        var (before, after) = context.RefreshMrr();
        await book.AppendVersionAsync(subscription, today, SubscriptionChangeTypes.DunningResolved, before, after, "Overdue invoices paid", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Applies a level of the dunning to the subscription of an invoice: the suspension (3) or the cancellation (4).</summary>
    /// <param name="subscriptionId">The subscription.</param>
    /// <param name="level">The level.</param>
    /// <param name="invoice">The overdue invoice.</param>
    /// <param name="today">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    public Task ApplyAsync(Guid subscriptionId, int level, Invoice invoice, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return ApplyCoreAsync(subscriptionId, level, invoice, today, cancellationToken);
    }

    private async Task ApplyCoreAsync(Guid subscriptionId, int level, Invoice invoice, DateOnly today, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(subscriptionId, cancellationToken).ConfigureAwait(false);
        var subscription = context.Subscription;
        if (subscription.IsCancelled)
        {
            return;
        }

        if (level == SuspensionLevel)
        {
            var live = string.Equals(subscription.Status, SubscriptionStatuses.Active, StringComparison.Ordinal)
                || string.Equals(subscription.Status, SubscriptionStatuses.PastDue, StringComparison.Ordinal)
                || string.Equals(subscription.Status, SubscriptionStatuses.Trialing, StringComparison.Ordinal);
            if (live)
            {
                subscription.SetStatus(SubscriptionStatuses.Suspended);
                var (before, after) = context.RefreshMrr(counted: false);
                await book.AppendVersionAsync(subscription, today, SubscriptionChangeTypes.DunningSuspension, before, after, $"Invoice {invoice.InvoiceNumber} unpaid", cancellationToken).ConfigureAwait(false);
            }

            return;
        }

        var reason = $"Non-payment of invoice {invoice.InvoiceNumber}";
        subscription.Cancel(reason, CancellationReasonCodes.NonPayment, CancellationTypes.Immediate, atPeriodEnd: false, today, cancelledAt: null);
        await lifecycle.CloseAsync(context, SubscriptionStatuses.Cancelled, today, reason, cancellationToken).ConfigureAwait(false);
    }
}
