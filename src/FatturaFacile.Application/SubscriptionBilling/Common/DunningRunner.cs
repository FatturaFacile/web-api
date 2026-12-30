// <copyright file="DunningRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The daily dunning of the subscription invoices (Laravel "DunningService::processDunning"): the cases of the paid invoices are closed
/// (a subscription without other open case is active again), the collection retries that are due are announced, and the overdue
/// invoices escalate along the policy of the company: reminder, formal notice, suspension of the subscription and cancellation for
/// non-payment. The reminders are recorded on the case but not mailed. Every step is saved.
/// </summary>
/// <param name="records">The dunning cases.</param>
/// <param name="policies">The dunning policies.</param>
/// <param name="schedules">The billed periods.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="effects">What the dunning does to a subscription.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DunningRunner(
    IRepository<DunningRecord> records,
    IRepository<DunningPolicy> policies,
    IRepository<InvoiceSchedule> schedules,
    IRepository<Invoice> invoices,
    DunningEffects effects,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
{
    private const int ErrorMaxLength = 500;

    /// <summary>Gets the escalation level an overdue invoice reaches along a policy.</summary>
    /// <param name="daysOverdue">The days the invoice is overdue.</param>
    /// <param name="policy">The policy.</param>
    /// <returns>The level, from 0 (none yet) to 4.</returns>
    public static int TargetLevel(int daysOverdue, DunningPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return daysOverdue switch
        {
            _ when daysOverdue >= policy.TerminationDays => DunningEffects.TerminationLevel,
            _ when daysOverdue >= policy.SuspensionDays => DunningEffects.SuspensionLevel,
            _ when daysOverdue >= policy.FormalNoticeDays => DunningCases.FormalNoticeLevel,
            _ when daysOverdue >= policy.SoftReminderDays => 1,
            _ => 0,
        };
    }

    /// <summary>Runs the dunning of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The retries announced, the escalations, the cases resolved and the invoices that failed.</returns>
    public async Task<DunningRunResultDto> RunAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var now = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        var saved = (await policies.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).OrderByDescending(p => p.IsDefault).ThenBy(p => p.CreatedAt).FirstOrDefault();
        var policy = saved ?? new DunningPolicy();
        var resolved = await ResolvePaidAsync(today, now, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var announced = await AnnounceRetriesAsync(now, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var periods = await schedules.ListAsync(
            s => (s.BillingKind == InvoiceScheduleKinds.Recurring || s.BillingKind == InvoiceScheduleKinds.Proration)
                && s.Status == InvoiceScheduleStatuses.Invoiced
                && s.InvoiceId != null,
            cancellationToken).ConfigureAwait(false);
        var invoiceIds = periods.Select(s => s.InvoiceId!.Value).Distinct().ToArray();
        var overdue = (await invoices.ListAsync(
            i => invoiceIds.Contains(i.Id) && i.Status == InvoiceStatuses.Posted && i.PaymentStatus != InvoiceStatuses.Paid,
            cancellationToken).ConfigureAwait(false)).Where(i => i.DueDate < today).ToDictionary(i => i.Id);
        var escalations = 0;
        var errors = new List<DunningRunErrorDto>();
        foreach (var period in periods.Where(p => overdue.ContainsKey(p.InvoiceId!.Value)).DistinctBy(p => p.InvoiceId))
        {
            var invoice = overdue[period.InvoiceId!.Value];
            try
            {
                if (await EscalateAsync(period.SubscriptionId, invoice, policy, saved?.Id, today, now, cancellationToken).ConfigureAwait(false))
                {
                    escalations++;
                }

                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (DomainException exception)
            {
                var message = (exception as RequestValidationException)?.Errors.Values.SelectMany(m => m).FirstOrDefault() ?? exception.Message;
                errors.Add(new DunningRunErrorDto(invoice.Id, message.Length > ErrorMaxLength ? message[..ErrorMaxLength] : message));
            }
        }

        return new DunningRunResultDto(announced, escalations, resolved, errors);
    }

    private static Dictionary<string, string?> Fields(string key, string value) => new(StringComparer.Ordinal) { [key] = value };

    private async Task<int> ResolvePaidAsync(DateOnly today, DateTime now, CancellationToken cancellationToken)
    {
        var open = await records.ListAsync(r => r.Status == DunningRecordStatuses.Active, cancellationToken).ConfigureAwait(false);
        var ids = open.Select(r => r.InvoiceId).Distinct().ToArray();
        var paid = (await invoices.ListAsync(i => ids.Contains(i.Id) && i.PaymentStatus == InvoiceStatuses.Paid, cancellationToken).ConfigureAwait(false)).Select(i => i.Id).ToHashSet();
        var closed = open.Where(r => paid.Contains(r.InvoiceId)).ToList();
        var closedIds = closed.Select(r => r.Id).ToHashSet();
        foreach (var record in closed)
        {
            record.Resolve(now, DunningLog.Append(record.CommunicationsLog, now, "paid", new Dictionary<string, string?>(StringComparer.Ordinal)));
            records.Update(record);
            var subscriptionId = record.SubscriptionId;
            if (!open.Any(o => o.SubscriptionId == subscriptionId && !closedIds.Contains(o.Id)))
            {
                await effects.RestoreAsync(subscriptionId, today, cancellationToken).ConfigureAwait(false);
            }
        }

        return closed.Count;
    }

    private async Task<int> AnnounceRetriesAsync(DateTime now, CancellationToken cancellationToken)
    {
        var due = (await records.ListAsync(r => r.Status == DunningRecordStatuses.Active && r.NextRetryAt != null && r.NextRetryAt <= now, cancellationToken).ConfigureAwait(false)).ToList();
        foreach (var record in due)
        {
            record.AnnounceRetry(now, DunningLog.Append(record.CommunicationsLog, now, "collection_retry_due", new Dictionary<string, string?>(StringComparer.Ordinal)));
            records.Update(record);
        }

        return due.Count;
    }

    private async Task<bool> EscalateAsync(Guid subscriptionId, Invoice invoice, DunningPolicy policy, Guid? policyId, DateOnly today, DateTime now, CancellationToken cancellationToken)
    {
        var daysOverdue = today.DayNumber - invoice.DueDate!.Value.DayNumber;
        var target = TargetLevel(daysOverdue, policy);
        if (target == 0)
        {
            return false;
        }

        var open = (await records.ListAsync(r => r.InvoiceId == invoice.Id && r.Status == DunningRecordStatuses.Active, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var record = open is null ? null : await records.GetByIdAsync(open.Id, cancellationToken).ConfigureAwait(false);
        if (record is null)
        {
            record = new DunningRecord(subscriptionId, invoice.Id, policyId);
            await records.AddAsync(record, cancellationToken).ConfigureAwait(false);
        }

        record.SetDaysOverdue(daysOverdue);
        if (target <= record.DunningLevel && !string.Equals(record.ActionTaken, DunningActions.Opened, StringComparison.Ordinal))
        {
            return false;
        }

        if (target >= DunningEffects.SuspensionLevel)
        {
            await effects.ApplyAsync(subscriptionId, target, invoice, today, cancellationToken).ConfigureAwait(false);
        }

        record.Escalate(target, now, DunningLog.Append(record.CommunicationsLog, now, DunningActions.OfLevel(target), Fields("level", target.ToString(CultureInfo.InvariantCulture))));
        return true;
    }
}
