// <copyright file="BillingPlanBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Creates a billing plan on a sales order (Laravel "OrderBillingService::createPlan"). The plan is refused once part of the
/// order is invoiced, when the order already has an active plan and when its items add up to more than the net total of the
/// order. The plan is numbered from the "billing_plan" series of the year. Nothing is saved.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="orderLines">The order line store.</param>
/// <param name="plans">The billing plan repository.</param>
/// <param name="items">The billing plan item repository.</param>
/// <param name="sequence">The document number series.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class BillingPlanBuilder(
    IRepository<SalesOrder> orders,
    SalesOrderLineStore orderLines,
    IRepository<BillingSchedule> plans,
    IRepository<BillingScheduleItem> items,
    IDocumentSequence sequence,
    ITenantCalendar calendar)
{
    /// <summary>
    /// The error key of the order rules.
    /// </summary>
    public const string OrderField = "sales_order_id";

    private const decimal Hundred = 100m;

    /// <summary>
    /// Builds and tracks a plan and its items.
    /// </summary>
    /// <param name="orderId">The order the plan bills.</param>
    /// <param name="inputs">The validated items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan and its items, tracked for insertion.</returns>
    /// <exception cref="EntityNotFoundException">The order does not exist.</exception>
    /// <exception cref="RequestValidationException">The order cannot take a plan, or the items are not valid.</exception>
    public Task<(BillingSchedule Plan, IReadOnlyList<BillingScheduleItem> Items)> BuildAsync(Guid orderId, IReadOnlyList<BillingPlanItemInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return BuildCoreAsync(orderId, inputs, cancellationToken);
    }

    private static decimal AmountOf(BillingPlanItemInput input, decimal orderNet) =>
        input.Amount.Value is { } amount
            ? DocumentTotalsCalculator.Round(amount)
            : DocumentTotalsCalculator.Round(orderNet * (input.Percentage.Value ?? 0m) / Hundred);

    private async Task<(BillingSchedule Plan, IReadOnlyList<BillingScheduleItem> Items)> BuildCoreAsync(Guid orderId, IReadOnlyList<BillingPlanItemInput> inputs, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), orderId);
        if (string.Equals(order.Status, SalesOrderStatus.Cancelled, StringComparison.Ordinal) || string.Equals(order.Status, SalesOrderStatus.Rejected, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(SalesOrderInvoicer.OrderField, "A cancelled order cannot be invoiced.");
        }

        if (!string.Equals(order.BillingStatus, SalesOrder.BillingUnbilled, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(OrderField, "Part of the order is already invoiced: it cannot get a billing plan.");
        }

        if (await plans.AnyAsync(p => p.SalesOrderId == orderId && p.Status == BillingPlanStatuses.Active, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(OrderField, "The order already has an active billing plan.");
        }

        var orderNet = OrderVatSplit.NetByRate(await orderLines.ListAsync(orderId, cancellationToken).ConfigureAwait(false)).Sum(b => b.Net);
        var amounts = new List<decimal>(inputs.Count);
        for (var index = 0; index < inputs.Count; index++)
        {
            var value = AmountOf(inputs[index], orderNet);
            if (value <= 0m)
            {
                throw RequestValidationException.ForField($"items.{index.ToString(CultureInfo.InvariantCulture)}.amount", "Every billing plan item must have a positive amount.");
            }

            amounts.Add(value);
        }

        var total = amounts.Sum();
        if (total > orderNet)
        {
            throw RequestValidationException.ForField("items", "The billing plan exceeds the net total of the order.");
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var number = await sequence.NextAsync(DocumentTypes.BillingPlan, today.Year, cancellationToken).ConfigureAwait(false);
        var dates = inputs.Select(i => i.TargetDate.Value!.Value).Order().ToList();
        var plan = new BillingSchedule(order.ContactId, order.Id, number.Number, order.Currency);
        plan.Plan(DocumentTotalsCalculator.Round(total), dates[0], dates[^1]);
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        var created = new List<BillingScheduleItem>(inputs.Count);
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            var item = new BillingScheduleItem(plan.Id, input.Name.Value!.Trim(), amounts[index], input.TargetDate.Value!.Value);
            item.SetOrigin(input.MilestoneId.Value, input.Percentage.Value is { } percentage ? DocumentTotalsCalculator.Round(percentage) : null);
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            created.Add(item);
        }

        return (plan, created);
    }
}
