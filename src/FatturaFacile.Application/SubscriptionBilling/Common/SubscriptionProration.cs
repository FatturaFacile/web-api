// <copyright file="SubscriptionProration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The pro rata changes of a subscription (Laravel "SubscriptionLifecycleService": the proration, a plan change, a quantity change and
/// the refund of a cancellation): the change is settled against the billed period that contains its effective day, with a proration
/// invoice for a charge and a credit note on the invoice of the period for a refund. The caller saves.
/// </summary>
/// <param name="schedules">The billed periods.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="invoicer">The invoicing door of the subscriptions.</param>
/// <param name="book">The books of the subscriptions.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="revenue">The scheduling of the revenue of the invoices.</param>
public sealed class SubscriptionProration(
    IRepository<InvoiceSchedule> schedules,
    IRepository<Invoice> invoices,
    SubscriptionInvoicer invoicer,
    SubscriptionBook book,
    ITenantCalendar calendar,
    RevenueScheduler revenue)
{
    /// <summary>Gets the share of an amount for the days left in a billed period from a day.</summary>
    /// <param name="billed">The billed period, or <see langword="null"/>.</param>
    /// <param name="effective">The day.</param>
    /// <param name="amount">The amount of a full period.</param>
    /// <returns>The days left, the days of the period and the share of the amount.</returns>
    public static (int Remaining, int Total, decimal Amount) Prorate(InvoiceSchedule? billed, DateOnly effective, decimal amount)
    {
        if (billed is null)
        {
            return (0, 0, 0m);
        }

        var total = BillingCalendar.Days(billed.ServicePeriodStart, billed.ServicePeriodEnd);
        var from = effective > billed.ServicePeriodStart ? effective : billed.ServicePeriodStart;
        var remaining = BillingCalendar.Days(from, billed.ServicePeriodEnd);
        return (remaining, total, SubscriptionMoney.Round2(amount * SubscriptionMoney.Divide(remaining, Math.Max(1, total))));
    }

    /// <summary>Gets the invoiced recurring period that contains a day.</summary>
    /// <param name="subscriptionId">The subscription.</param>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The period, or <see langword="null"/> when none is invoiced.</returns>
    public async Task<InvoiceSchedule?> BilledPeriodAsync(Guid subscriptionId, DateOnly date, CancellationToken cancellationToken)
    {
        var rows = await schedules.ListAsync(
            s => s.SubscriptionId == subscriptionId && s.ServicePeriodStart <= date && s.ServicePeriodEnd >= date,
            cancellationToken).ConfigureAwait(false);
        return rows
            .Where(s => string.Equals(s.BillingKind, InvoiceScheduleKinds.Recurring, StringComparison.Ordinal) && string.Equals(s.Status, InvoiceScheduleStatuses.Invoiced, StringComparison.Ordinal))
            .OrderByDescending(s => s.ServicePeriodStart)
            .FirstOrDefault();
    }

    /// <summary>Computes the proration of a move to a plan and a quantity at a day, without applying it.</summary>
    /// <param name="context">The subscription.</param>
    /// <param name="newPlan">The plan after the change.</param>
    /// <param name="newTiers">The tiers of the plan after the change.</param>
    /// <param name="effective">The day the change takes effect.</param>
    /// <param name="quantity">The quantity after the change, or <see langword="null"/> to keep it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proration.</returns>
    public Task<ProrationDto> CalculateAsync(SubscriptionContext context, SubscriptionPlan newPlan, IReadOnlyList<PricingTier> newTiers, DateOnly effective, decimal? quantity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(newPlan);
        ArgumentNullException.ThrowIfNull(newTiers);
        return RunAsync();

        async Task<ProrationDto> RunAsync()
        {
            var current = context.PeriodAmount();
            var planItem = context.PlanItem;
            var planShareNow = planItem is null ? 0m : PricingCalculator.ItemAmount(planItem, context.Plan, context.Tiers);
            var planShareNew = planItem is null ? 0m : PricingCalculator.ItemAmount(planItem, newPlan, newTiers, quantity ?? planItem.Quantity);
            var updated = SubscriptionMoney.Round2(current - planShareNow + planShareNew);
            var billed = await BilledPeriodAsync(context.Subscription.Id, effective, cancellationToken).ConfigureAwait(false);
            var (remaining, total, amount) = Prorate(billed, effective, updated - current);
            return new ProrationDto(billed?.ServicePeriodStart, billed?.ServicePeriodEnd, remaining, total, current, updated, amount);
        }
    }

    /// <summary>
    /// Applies a price change to a subscription and settles its proration against the billed period: the recurring amount before and
    /// after, the proration documents, the recurring revenue and the version.
    /// </summary>
    /// <param name="context">The subscription.</param>
    /// <param name="mutate">Changes the subscription, its lines or its plan.</param>
    /// <param name="change">The kind of change, see <see cref="SubscriptionChangeTypes"/>.</param>
    /// <param name="effective">The day the change takes effect.</param>
    /// <param name="reason">Why.</param>
    /// <param name="figures">The figures before and after, kept in the snapshot of the version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    public Task ApplyChangeAsync(SubscriptionContext context, Action mutate, string change, DateOnly effective, string reason, IReadOnlyDictionary<string, string> figures, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(mutate);
        ArgumentNullException.ThrowIfNull(figures);
        return RunAsync();

        async Task RunAsync()
        {
            var oldAmount = context.PeriodAmount();
            mutate();
            var newAmount = context.PeriodAmount();
            var billed = await BilledPeriodAsync(context.Subscription.Id, effective, cancellationToken).ConfigureAwait(false);
            var (_, _, proration) = Prorate(billed, effective, newAmount - oldAmount);
            var extra = new Dictionary<string, string>(figures, StringComparer.Ordinal);
            if (billed is not null && proration > 0m)
            {
                Merge(extra, await ChargeAsync(context, billed, effective, proration, change, cancellationToken).ConfigureAwait(false));
            }
            else if (billed is not null && proration < 0m)
            {
                Merge(extra, await CreditAsync(context, billed, effective, Math.Abs(proration), $"Proration credit: {change}", cancellationToken).ConfigureAwait(false));
            }

            foreach (var item in context.Items)
            {
                item.SetSubtotal(PricingCalculator.ItemAmount(item, context.Plan, context.Tiers));
            }

            var counted = context.Subscription.Status is not (SubscriptionStatuses.Trialing or SubscriptionStatuses.Paused or SubscriptionStatuses.Suspended);
            var (before, after) = context.RefreshMrr(counted);
            await book.AppendVersionAsync(context.Subscription, new VersionEntry(effective, change, before, after, reason) { Proration = proration, Extra = extra }, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Refunds the unused days of the billed period from a day, with a credit note on its invoice.
    /// </summary>
    /// <param name="context">The subscription.</param>
    /// <param name="effective">The day.</param>
    /// <param name="label">The label of the credit note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The credited net amount, or <see langword="null"/> when there is nothing to refund.</returns>
    public Task<decimal?> RefundUnusedPeriodAsync(SubscriptionContext context, DateOnly effective, string label, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return RunAsync();

        async Task<decimal?> RunAsync()
        {
            var billed = await BilledPeriodAsync(context.Subscription.Id, effective, cancellationToken).ConfigureAwait(false);
            if (billed is null)
            {
                return null;
            }

            var periodAmount = Math.Min(context.PeriodAmount(), SubscriptionMoney.Round2(billed.NetAmount));
            var (_, _, refund) = Prorate(billed, effective, periodAmount);
            if (refund <= 0m)
            {
                return null;
            }

            _ = await CreditAsync(context, billed, effective, refund, label, cancellationToken).ConfigureAwait(false);
            return refund;
        }
    }

    private static void Merge(Dictionary<string, string> target, IReadOnlyDictionary<string, string> documents)
    {
        foreach (var (key, value) in documents)
        {
            target[key] = value;
        }
    }

    private static string Text(decimal amount) => amount.ToString(CultureInfo.InvariantCulture);

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<IReadOnlyDictionary<string, string>> ChargeAsync(SubscriptionContext context, InvoiceSchedule billed, DateOnly effective, decimal amount, string change, CancellationToken cancellationToken)
    {
        var subscription = context.Subscription;
        var end = billed.ServicePeriodEnd;
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var date = effective > today ? today : effective;
        var description = $"Proration ({change}) {Day(effective)} - {Day(end)}";
        var schedule = new InvoiceSchedule(subscription.Id, InvoiceScheduleKinds.Proration, date, effective, end, InvoiceScheduleStatuses.Processing);
        schedule.Claim(amount);
        await schedules.AddAsync(schedule, cancellationToken).ConfigureAwait(false);
        var taxRate = await invoicer.TaxRateAsync(item: null, context.Plan, cancellationToken).ConfigureAwait(false);
        var draft = new InvoiceLineDraft(description, 1m, amount, taxRate) { CompetenceStartDate = effective, CompetenceEndDate = end };
        var invoice = await invoicer.InvoiceAsync(subscription, [draft], date, $"Subscription {subscription.SubscriptionNumber}: {description}", cancellationToken).ConfigureAwait(false);
        schedule.MarkInvoiced(invoice.Id, invoice.TotalGross, invoice.TotalNet);
        await revenue.ScheduleInvoiceAsync(subscription, context.Plan, invoice, schedule, [new RevenueLine(description, amount, PointInTime: false, effective, end)], cancellationToken).ConfigureAwait(false);
        return new Dictionary<string, string>(StringComparer.Ordinal) { ["proration_invoice_id"] = invoice.Id.ToString("D", CultureInfo.InvariantCulture) };
    }

    /// <summary>
    /// Credits the unused part of the billed period with a credit note on its invoice. A draft invoice cannot be credited: the amount is
    /// left on the version for the accountant.
    /// </summary>
    /// <param name="context">The subscription.</param>
    /// <param name="billed">The billed period.</param>
    /// <param name="effective">The day the credit starts.</param>
    /// <param name="amount">The net amount to credit.</param>
    /// <param name="label">The label of the credit note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The credit note, or the credit left unapplied.</returns>
    private async Task<IReadOnlyDictionary<string, string>> CreditAsync(SubscriptionContext context, InvoiceSchedule billed, DateOnly effective, decimal amount, string label, CancellationToken cancellationToken)
    {
        var invoice = billed.InvoiceId is { } invoiceId ? await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) : null;
        if (invoice is null || !string.Equals(invoice.Status, InvoiceStatuses.Posted, StringComparison.Ordinal))
        {
            return new Dictionary<string, string>(StringComparer.Ordinal) { ["unapplied_credit"] = Text(amount) };
        }

        var credited = Math.Min(amount, SubscriptionMoney.Round2(invoice.TotalNet));
        var description = $"{label} {Day(effective)} - {Day(billed.ServicePeriodEnd)}";
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var taxRate = await invoicer.TaxRateAsync(item: null, context.Plan, cancellationToken).ConfigureAwait(false);
        var line = new InvoiceLineInput(ProductId: null, description, 1m, credited, taxRate, 0m, CompetenceStartDate: effective, CompetenceEndDate: billed.ServicePeriodEnd);
        var creditNote = await invoicer.CreditNoteAsync(invoice, [line], today, $"Subscription {context.Subscription.SubscriptionNumber}: {description}", cancellationToken).ConfigureAwait(false);
        var schedule = new InvoiceSchedule(context.Subscription.Id, InvoiceScheduleKinds.Credit, today, effective, billed.ServicePeriodEnd, InvoiceScheduleStatuses.Invoiced);
        schedule.MarkCredited(invoice.Id, creditNote.Id, creditNote.TotalGross, credited);
        await schedules.AddAsync(schedule, cancellationToken).ConfigureAwait(false);
        await revenue.ScheduleCreditAsync(context.Subscription, context.Plan, creditNote, schedule, new RevenueLine(description, credited, PointInTime: false, effective, billed.ServicePeriodEnd), cancellationToken).ConfigureAwait(false);
        return new Dictionary<string, string>(StringComparer.Ordinal) { ["credit_note_id"] = creditNote.Id.ToString("D", CultureInfo.InvariantCulture) };
    }
}
