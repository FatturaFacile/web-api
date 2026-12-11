// <copyright file="CancelSubscriptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="CancelSubscriptionCommand"/> (Laravel "SubscriptionLifecycleService::cancelSubscription"): an end-of-term
/// cancellation is scheduled; an immediate one refunds the unused days of the billed period and closes the subscription, or schedules
/// the closing when it is dated in the future.
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="lifecycle">The status changes of a subscription.</param>
/// <param name="proration">The pro rata changes.</param>
/// <param name="book">The books of the subscriptions.</param>
/// <param name="reader">The subscription presenter.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelSubscriptionCommandHandler(
    SubscriptionLoader loader,
    SubscriptionLifecycle lifecycle,
    SubscriptionProration proration,
    SubscriptionBook book,
    SubscriptionReader reader,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<CancelSubscriptionCommand, SubscriptionDto>
{
    /// <summary>The label of the credit note of the unused period.</summary>
    public const string RefundLabel = "Refund of the unused period after cancellation";

    /// <inheritdoc/>
    public Task<SubscriptionDto> Handle(CancelSubscriptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <summary>
    /// Gets the day a cancellation at the end of the term takes effect: after one more term when the notice period of an automatically
    /// renewing term has passed, the next period when the subscription has no term.
    /// </summary>
    /// <param name="subscription">The subscription.</param>
    /// <param name="today">Today.</param>
    /// <returns>The day.</returns>
    internal static DateOnly EndOfTermDate(Subscription subscription, DateOnly today)
    {
        if (subscription.TermEndDate is not { } termEnd)
        {
            return subscription.CurrentPeriodStart;
        }

        var deadline = termEnd.AddDays(-subscription.CancellationNoticeDays);
        return subscription.AutoRenew && today > deadline
            ? termEnd.AddDays(1).AddMonths(Math.Max(1, subscription.ContractTermMonths))
            : termEnd.AddDays(1);
    }

    private async Task<SubscriptionDto> HandleCoreAsync(CancelSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(command.SubscriptionId, cancellationToken).ConfigureAwait(false);
        var subscription = context.Subscription;
        if (subscription.IsCancelled)
        {
            throw SubscriptionBillingErrors.AlreadyClosed();
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var reason = command.Reason.Value!;
        var code = command.ReasonCode.Value ?? CancellationReasonCodes.Other;
        var figures = new Dictionary<string, string>(StringComparer.Ordinal) { ["reason_code"] = code };
        if (string.Equals(command.CancellationType.Value, CancellationTypes.EndOfTerm, StringComparison.Ordinal))
        {
            var scheduled = EndOfTermDate(subscription, today);
            subscription.Cancel(reason, code, CancellationTypes.EndOfTerm, atPeriodEnd: true, scheduled, cancelledAt: null);
            var mrr = SubscriptionMoney.Round2(subscription.Mrr);
            await book.AppendVersionAsync(subscription, new VersionEntry(scheduled, SubscriptionChangeTypes.CancellationScheduled, mrr, mrr, reason) { Extra = figures }, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var effective = command.CancellationDate.Value ?? today;
            var refund = command.Refund.Value ?? true
                ? await proration.RefundUnusedPeriodAsync(context, effective, RefundLabel, cancellationToken).ConfigureAwait(false)
                : null;
            subscription.Cancel(reason, code, CancellationTypes.Immediate, atPeriodEnd: false, effective, await calendar.NowAsync(cancellationToken).ConfigureAwait(false));
            if (effective <= today)
            {
                await lifecycle.CloseAsync(context, SubscriptionStatuses.Cancelled, effective, reason, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                var mrr = SubscriptionMoney.Round2(subscription.Mrr);
                await book.AppendVersionAsync(subscription, new VersionEntry(effective, SubscriptionChangeTypes.CancellationScheduled, mrr, mrr, reason) { Proration = refund ?? 0m, Extra = figures }, cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([subscription], detailed: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
