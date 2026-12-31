// <copyright file="DunningCases.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The dunning cases of the subscription invoices (Laravel "DunningService::recordCollectionFailure"): a failed collection opens a
/// case, schedules the next retry along the policy of the company and marks the subscription past due; when the retries are used up the
/// case is raised to the formal notice. The caller saves.
/// </summary>
/// <param name="records">The dunning cases.</param>
/// <param name="policies">The dunning policies.</param>
/// <param name="schedules">The billed periods.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="currentUser">The signed-in user.</param>
public sealed class DunningCases(
    IRepository<DunningRecord> records,
    IRepository<DunningPolicy> policies,
    IRepository<InvoiceSchedule> schedules,
    IRepository<Invoice> invoices,
    ITenantCalendar calendar,
    ICurrentUserService currentUser)
{
    /// <summary>The level of the formal notice.</summary>
    public const int FormalNoticeLevel = 2;

    /// <summary>Records a failed collection of an issued, unpaid invoice of a subscription and schedules the next retry.</summary>
    /// <param name="context">The subscription.</param>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="reason">Why the collection failed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dunning case, tracked.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The invoice is not an unpaid issued invoice of the subscription.</exception>
    public Task<DunningRecord> RecordCollectionFailureAsync(SubscriptionContext context, Guid invoiceId, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return RunAsync();

        async Task<DunningRecord> RunAsync()
        {
            var subscription = context.Subscription;
            var belongs = await schedules.AnyAsync(
                s => s.SubscriptionId == subscription.Id
                    && s.InvoiceId == invoiceId
                    && (s.BillingKind == InvoiceScheduleKinds.Recurring || s.BillingKind == InvoiceScheduleKinds.Proration),
                cancellationToken).ConfigureAwait(false);
            var invoice = belongs ? await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) : null;
            if (invoice is null || !string.Equals(invoice.Status, InvoiceStatuses.Posted, StringComparison.Ordinal) || string.Equals(invoice.PaymentStatus, InvoiceStatuses.Paid, StringComparison.Ordinal))
            {
                throw SubscriptionBillingErrors.InvoiceNotUnpaid();
            }

            var saved = (await policies.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).OrderByDescending(p => p.IsDefault).ThenBy(p => p.CreatedAt).FirstOrDefault();
            var policy = saved ?? new DunningPolicy();
            var open = (await records.ListAsync(r => r.InvoiceId == invoiceId && r.Status == DunningRecordStatuses.Active, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            var record = open is null ? null : await records.GetByIdAsync(open.Id, cancellationToken).ConfigureAwait(false);
            if (record is null)
            {
                record = new DunningRecord(subscription.Id, invoiceId, saved?.Id);
                await records.AddAsync(record, cancellationToken).ConfigureAwait(false);
            }

            var now = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
            var retryCount = record.RetryCount + 1;
            var retriesLeft = retryCount <= policy.MaxCollectionRetries;
            var failure = new Dictionary<string, string?>(StringComparer.Ordinal) { ["reason"] = reason, ["actor"] = currentUser.UserId?.ToString("D", CultureInfo.InvariantCulture) };
            record.RecordFailure(
                retryCount,
                retriesLeft ? now.AddDays(policy.RetryIntervalDays) : null,
                reason,
                now,
                DunningLog.Append(record.CommunicationsLog, now, "collection_failed", failure));
            if (!retriesLeft && record.DunningLevel < FormalNoticeLevel)
            {
                var level = new Dictionary<string, string?>(StringComparer.Ordinal) { ["level"] = FormalNoticeLevel.ToString(CultureInfo.InvariantCulture) };
                record.Escalate(FormalNoticeLevel, now, DunningLog.Append(record.CommunicationsLog, now, DunningActions.OfLevel(FormalNoticeLevel), level));
            }

            if (string.Equals(subscription.Status, SubscriptionStatuses.Active, StringComparison.Ordinal) || string.Equals(subscription.Status, SubscriptionStatuses.Trialing, StringComparison.Ordinal))
            {
                subscription.SetStatus(SubscriptionStatuses.PastDue);
            }

            return record;
        }
    }
}
