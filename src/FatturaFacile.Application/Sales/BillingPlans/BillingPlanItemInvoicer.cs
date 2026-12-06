// <copyright file="BillingPlanItemInvoicer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Issues the invoice of one item of a billing plan (Laravel "OrderBillingService::invoicePlanItem"). The amount of the item is
/// split over the VAT rates of the order in proportion to their net; the plan keeps its billed and remaining amounts and the order
/// its billing status. Every refusal is raised before anything is staged.
/// </summary>
/// <param name="plans">The billing plan repository.</param>
/// <param name="items">The billing plan item repository.</param>
/// <param name="orders">The order repository.</param>
/// <param name="orderLines">The order line store.</param>
/// <param name="issuer">The service that numbers and issues a document.</param>
/// <param name="completion">The service that completes the creation of an invoice.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class BillingPlanItemInvoicer(
    IRepository<BillingSchedule> plans,
    IRepository<BillingScheduleItem> items,
    IRepository<SalesOrder> orders,
    SalesOrderLineStore orderLines,
    InvoiceIssuer issuer,
    InvoiceCompletion completion,
    ITenantCalendar calendar)
{
    /// <summary>
    /// The error key of the item rules.
    /// </summary>
    public const string ItemField = "item";

    /// <summary>
    /// Invoices a pending item of an active plan.
    /// </summary>
    /// <param name="planId">The billing plan.</param>
    /// <param name="itemId">The item of the plan.</param>
    /// <param name="overrides">What the caller stated for the header of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    /// <exception cref="EntityNotFoundException">The plan, its item or its order does not exist.</exception>
    /// <exception cref="RequestValidationException">The plan is not active, the item is not pending or the order was cancelled.</exception>
    public Task<InvoiceDto> InvoiceAsync(Guid planId, Guid itemId, BillingOverrides overrides, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(overrides);
        return InvoiceCoreAsync(planId, itemId, overrides, cancellationToken);
    }

    private async Task<InvoiceDto> InvoiceCoreAsync(Guid planId, Guid itemId, BillingOverrides overrides, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(planId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BillingSchedule), planId);
        var item = (await items.ListAsync(i => i.BillingScheduleId == planId && i.Id == itemId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw EntityNotFoundException.For(nameof(BillingScheduleItem), itemId);
        if (!string.Equals(plan.Status, BillingPlanStatuses.Active, StringComparison.Ordinal) || !item.IsPending)
        {
            throw RequestValidationException.ForField(ItemField, "This billing plan item cannot be invoiced.");
        }

        var order = await orders.GetByIdAsync(plan.SalesOrderId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), plan.SalesOrderId);
        if (string.Equals(order.Status, SalesOrderStatus.Cancelled, StringComparison.Ordinal) || string.Equals(order.Status, SalesOrderStatus.Rejected, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(SalesOrderInvoicer.OrderField, "A cancelled order cannot be invoiced.");
        }

        var bases = OrderVatSplit.NetByRate(await orderLines.ListAsync(order.Id, cancellationToken).ConfigureAwait(false));
        var orderNet = bases.Sum(b => b.Net);
        var description = $"{item.MilestoneName} - order {order.OrderNumber}";
        IReadOnlyList<InvoiceLineDraft> drafts = [.. OrderVatSplit.Split(item.Amount, bases, orderNet).Select(share => new InvoiceLineDraft(description, 1m, share.Amount, share.Rate))];
        var (date, due) = await issuer.HeaderDatesAsync(overrides, cancellationToken).ConfigureAwait(false);
        await issuer.EnsureRateAsync(order.Currency, date, cancellationToken).ConfigureAwait(false);
        var invoice = await issuer.IssueAsync(
            plan.CustomerId,
            InvoiceTypes.Standard,
            date,
            order.Currency,
            created =>
            {
                overrides.Apply(created, due, defaultNotes: null);
                created.SetSources(quoteId: null, order.Id, deliveryNoteId: null, proformaId: null, relatedInvoiceId: null);
            },
            drafts,
            cancellationToken).ConfigureAwait(false);
        item.MarkInvoiced(invoice.Id, await calendar.NowAsync(cancellationToken).ConfigureAwait(false));
        items.Update(item);
        await RefreshPlanAsync(plan, item, order, cancellationToken).ConfigureAwait(false);
        return await completion.CompleteAsync(invoice, "invoiced_from_billing_plan", plan.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task RefreshPlanAsync(BillingSchedule plan, BillingScheduleItem invoiced, SalesOrder order, CancellationToken cancellationToken)
    {
        var all = await items.ListAsync(i => i.BillingScheduleId == plan.Id, cancellationToken).ConfigureAwait(false);
        var billed = all.Where(i => i.Id == invoiced.Id || string.Equals(i.Status, BillingPlanStatuses.ItemInvoiced, StringComparison.Ordinal)).Sum(i => i.Amount);
        var pending = all.Where(i => i.Id != invoiced.Id && i.IsPending).OrderBy(i => i.TargetDate).ToList();
        plan.RecordBilling(DocumentTotalsCalculator.Round(billed), pending.Count == 0 ? null : pending[0].TargetDate);
        plans.Update(plan);
        order.RecordPlanBilling(fullyBilled: pending.Count == 0);
        orders.Update(order);
    }
}
