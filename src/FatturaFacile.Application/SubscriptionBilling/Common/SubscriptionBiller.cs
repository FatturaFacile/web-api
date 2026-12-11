// <copyright file="SubscriptionBiller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// Recurring billing of one subscription (Laravel "RecurringBillingService::billSubscription"), billed in advance: each due period is
/// claimed by an invoice schedule, invoiced by the sales invoice engine and the period advances. A period that was invoiced is never
/// invoiced twice. The billing stops at the first failure, which is kept on a failed schedule that the next billing retries.
/// </summary>
/// <param name="schedules">The billed periods.</param>
/// <param name="lifecycle">The status changes of a subscription.</param>
/// <param name="invoicer">The invoicing door of the subscriptions.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubscriptionBiller(
    IRepository<InvoiceSchedule> schedules,
    SubscriptionLifecycle lifecycle,
    SubscriptionInvoicer invoicer,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
{
    /// <summary>The periods billed at most in one billing (the catch-up guard).</summary>
    public const int MaxPeriodsPerRun = 12;

    /// <summary>The note of a period with nothing to invoice.</summary>
    public const string NothingToInvoice = "Nothing to invoice for the period.";

    private const int MaxDescriptionLength = 1000;

    /// <summary>Bills the periods of a subscription that are due up to a day.</summary>
    /// <param name="context">The subscription.</param>
    /// <param name="horizon">The day up to which periods are due.</param>
    /// <param name="runDate">The day of the billing: an invoice is never dated after it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The periods invoiced and the error that stopped the billing.</returns>
    public Task<BillOutcome> BillAsync(SubscriptionContext context, DateOnly horizon, DateOnly runDate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return RunAsync();

        async Task<BillOutcome> RunAsync()
        {
            var invoiced = new List<InvoiceSchedule>();
            for (var step = 0; step < MaxPeriodsPerRun; step++)
            {
                var next = await BillNextPeriodAsync(context, horizon, runDate, cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                if (next.Error is not null)
                {
                    return new BillOutcome(invoiced, next.Error);
                }

                if (next.Done)
                {
                    break;
                }

                if (next.Schedule is { } schedule && string.Equals(schedule.Status, InvoiceScheduleStatuses.Invoiced, StringComparison.Ordinal))
                {
                    invoiced.Add(schedule);
                }
            }

            return new BillOutcome(invoiced, Error: null);
        }
    }

    private static string Describe(DomainException exception) =>
        (exception as RequestValidationException)?.Errors.Values.SelectMany(messages => messages).FirstOrDefault() ?? exception.Message;

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Cut(string text) => text.Length > MaxDescriptionLength ? text[..MaxDescriptionLength] : text;

    private static (decimal Quantity, decimal UnitPrice) QuantityAndPrice(SubscriptionItem item, decimal amount)
    {
        var quantity = SubscriptionMoney.Round4(item.Quantity);
        if (quantity is > 0m and not 1m)
        {
            var unitPrice = SubscriptionMoney.Round4(SubscriptionMoney.Divide(amount, quantity));
            if (SubscriptionMoney.Round2(quantity * unitPrice) == amount)
            {
                return (quantity, unitPrice);
            }
        }

        return (1m, amount);
    }

    private static (DateOnly Start, DateOnly End) PeriodOf(SubscriptionContext context, DateOnly start)
    {
        var subscription = context.Subscription;
        var (periodStart, periodEnd) = BillingCalendar.Period(subscription.Anchor, start, context.Plan.BillingInterval, context.Plan.IntervalCount, subscription.BillingAlignment);
        if (subscription.CancellationEffectiveDate is { } effective && effective > periodStart && effective <= periodEnd)
        {
            periodEnd = effective.AddDays(-1);
        }

        return (periodStart, periodEnd);
    }

    private static void Advance(SubscriptionContext context, DateOnly periodStart)
    {
        var subscription = context.Subscription;
        var plan = context.Plan;
        var next = BillingCalendar.NextPeriodStart(subscription.Anchor, periodStart, plan.BillingInterval, plan.IntervalCount, subscription.BillingAlignment);
        var (_, nextEnd) = BillingCalendar.Period(subscription.Anchor, next, plan.BillingInterval, plan.IntervalCount, subscription.BillingAlignment);
        subscription.MovePeriod(next, nextEnd);
    }

    private async Task<PeriodStep> BillNextPeriodAsync(SubscriptionContext context, DateOnly horizon, DateOnly runDate, CancellationToken cancellationToken)
    {
        var subscription = context.Subscription;
        if (subscription.IsLocked)
        {
            return PeriodStep.Finished;
        }

        await lifecycle.ApplyDueTransitionsAsync(context, horizon, cancellationToken).ConfigureAwait(false);
        var start = subscription.CurrentPeriodStart;
        if (!SubscriptionStatuses.Billable.Contains(subscription.Status, StringComparer.Ordinal) || start > horizon)
        {
            return PeriodStep.Finished;
        }

        if (string.Equals(subscription.Status, SubscriptionStatuses.Trialing, StringComparison.Ordinal))
        {
            await lifecycle.ConvertTrialAsync(context, cancellationToken).ConfigureAwait(false);
        }

        var (periodStart, periodEnd) = PeriodOf(context, start);
        var sameStart = await schedules.ListAsync(
            s => s.SubscriptionId == subscription.Id && s.ServicePeriodStart == periodStart,
            cancellationToken).ConfigureAwait(false);
        var claimed = sameStart.Any(s => string.Equals(s.BillingKind, InvoiceScheduleKinds.Recurring, StringComparison.Ordinal)
            && (string.Equals(s.Status, InvoiceScheduleStatuses.Processing, StringComparison.Ordinal) || string.Equals(s.Status, InvoiceScheduleStatuses.Invoiced, StringComparison.Ordinal)));
        InvoiceSchedule? schedule = null;
        if (!claimed)
        {
            schedule = await BillPeriodAsync(context, periodStart, periodEnd, runDate, cancellationToken).ConfigureAwait(false);
            if (string.Equals(schedule.Status, InvoiceScheduleStatuses.Failed, StringComparison.Ordinal))
            {
                return new PeriodStep(Done: true, schedule, schedule.Error);
            }
        }

        Advance(context, periodStart);
        return new PeriodStep(Done: false, schedule, Error: null);
    }

    private async Task<InvoiceSchedule> BillPeriodAsync(SubscriptionContext context, DateOnly periodStart, DateOnly periodEnd, DateOnly runDate, CancellationToken cancellationToken)
    {
        var subscription = context.Subscription;
        var first = !await schedules.AnyAsync(
            s => s.SubscriptionId == subscription.Id && s.BillingKind == InvoiceScheduleKinds.Recurring && s.Status == InvoiceScheduleStatuses.Invoiced,
            cancellationToken).ConfigureAwait(false);
        var lines = await RecurringLinesAsync(context, periodStart, periodEnd, first, cancellationToken).ConfigureAwait(false);
        var net = SubscriptionMoney.Round2(lines.Sum(l => l.Net));
        var invoiceDate = periodStart > runDate ? runDate : periodStart;
        var schedule = new InvoiceSchedule(subscription.Id, InvoiceScheduleKinds.Recurring, invoiceDate, periodStart, periodEnd, InvoiceScheduleStatuses.Processing);
        schedule.Claim(net);
        await schedules.AddAsync(schedule, cancellationToken).ConfigureAwait(false);
        if (lines.Count == 0 || net <= 0m)
        {
            schedule.Skip(NothingToInvoice);
            return schedule;
        }

        try
        {
            IReadOnlyList<InvoiceLineDraft> drafts = [.. lines.Select(l => new InvoiceLineDraft(l.Description, l.Quantity, l.UnitPrice, l.TaxRate) { CompetenceStartDate = l.Start, CompetenceEndDate = l.End })];
            var invoice = await invoicer.InvoiceAsync(subscription, drafts, invoiceDate, $"Subscription {subscription.SubscriptionNumber}: {Day(periodStart)} - {Day(periodEnd)}", cancellationToken).ConfigureAwait(false);
            schedule.MarkInvoiced(invoice.Id, invoice.TotalGross, invoice.TotalNet);
            subscription.RecordBilling(await calendar.NowAsync(cancellationToken).ConfigureAwait(false));
        }
        catch (DomainException exception)
        {
            schedule.Fail(Describe(exception));
        }

        return schedule;
    }

    private async Task<List<BillingLine>> RecurringLinesAsync(SubscriptionContext context, DateOnly periodStart, DateOnly periodEnd, bool first, CancellationToken cancellationToken)
    {
        var subscription = context.Subscription;
        var plan = context.Plan;
        var fraction = BillingCalendar.Fraction(subscription.Anchor, periodStart, periodEnd, plan.BillingInterval, plan.IntervalCount, subscription.BillingAlignment);
        var suffix = fraction < 1m ? $" (pro rata {BillingCalendar.Days(periodStart, periodEnd).ToString(CultureInfo.InvariantCulture)} days)" : string.Empty;
        var lines = new List<BillingLine>();
        foreach (var item in context.Items)
        {
            if (string.Equals(item.ItemType, SubscriptionItemTypes.UsageMeter, StringComparison.Ordinal) || item.MetricId is not null)
            {
                continue;
            }

            var amount = SubscriptionMoney.Round2(PricingCalculator.ItemAmount(item, plan, context.Tiers) * fraction);
            if (amount <= 0m)
            {
                continue;
            }

            var (quantity, unitPrice) = QuantityAndPrice(item, amount);
            var name = string.Equals(item.ItemType, SubscriptionItemTypes.Plan, StringComparison.Ordinal) ? plan.Name : item.Description;
            var taxRate = await invoicer.TaxRateAsync(item, plan, cancellationToken).ConfigureAwait(false);
            lines.Add(new BillingLine(Cut(name + suffix), quantity, unitPrice, taxRate, SubscriptionMoney.Round2(quantity * unitPrice), periodStart, periodEnd));
        }

        var setupFee = SubscriptionMoney.Round2(plan.SetupFee);
        if (first && setupFee > 0m)
        {
            var taxRate = await invoicer.TaxRateAsync(item: null, plan, cancellationToken).ConfigureAwait(false);
            lines.Add(new BillingLine("Setup fee: " + plan.Name, 1m, setupFee, taxRate, setupFee, periodStart, periodStart));
        }

        return lines;
    }

    private sealed record BillingLine(string Description, decimal Quantity, decimal UnitPrice, decimal TaxRate, decimal Net, DateOnly Start, DateOnly End);

    private sealed record PeriodStep(bool Done, InvoiceSchedule? Schedule, string? Error)
    {
        public static PeriodStep Finished { get; } = new(Done: true, Schedule: null, Error: null);
    }
}
