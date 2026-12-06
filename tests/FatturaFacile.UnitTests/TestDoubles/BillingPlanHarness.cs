// <copyright file="BillingPlanHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services every billing plan test needs, on top of the invoice harness.
/// </summary>
public sealed class BillingPlanHarness
{
    private int _planNumber;

    /// <summary>
    /// Initializes a new instance of the <see cref="BillingPlanHarness"/> class.
    /// </summary>
    public BillingPlanHarness()
    {
        Invoices.Sales.Sequence
            .Setup(s => s.NextAsync(DocumentTypes.BillingPlan, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Returns((string _, int year, CancellationToken _) =>
            {
                _planNumber++;
                var label = $"BP-{year.ToString(CultureInfo.InvariantCulture)}-{_planNumber.ToString("D4", CultureInfo.InvariantCulture)}";
                return Task.FromResult(new DocumentNumber(label, _planNumber, year));
            });
        Mapper = TestMapper.Create();
        Builder = new BillingPlanBuilder(Sales.Orders, Sales.Lines, Plans, Items, Sales.Sequence.Object, Sales.Calendar.Object);
        Assembler = new BillingPlanAssembler(Items, Mapper);
        Invoicer = new BillingPlanItemInvoicer(Plans, Items, Sales.Orders, Sales.Lines, Invoices.Issuer, Invoices.Completion, Sales.Calendar.Object);
    }

    /// <summary>
    /// Gets the invoice harness the billing plan services are built on.
    /// </summary>
    public InvoiceHarness Invoices { get; } = new();

    /// <summary>
    /// Gets the sales order harness.
    /// </summary>
    public SalesOrderHarness Sales => Invoices.Sales;

    /// <summary>
    /// Gets the repository of the billing plans.
    /// </summary>
    public InMemoryRepository<BillingSchedule> Plans => Invoices.BillingPlans;

    /// <summary>
    /// Gets the repository of the billing plan items.
    /// </summary>
    public InMemoryRepository<BillingScheduleItem> Items { get; } = new();

    /// <summary>
    /// Gets the object mapper.
    /// </summary>
    public AutoMapper.IMapper Mapper { get; }

    /// <summary>
    /// Gets the builder of the plans.
    /// </summary>
    public BillingPlanBuilder Builder { get; }

    /// <summary>
    /// Gets the assembler of the plan DTOs.
    /// </summary>
    public BillingPlanAssembler Assembler { get; }

    /// <summary>
    /// Gets the invoicer of the plan items.
    /// </summary>
    public BillingPlanItemInvoicer Invoicer { get; }

    /// <summary>
    /// Builds an item input stating a percentage of the order.
    /// </summary>
    /// <param name="name">The milestone name.</param>
    /// <param name="percentage">The share of the net total of the order.</param>
    /// <param name="date">The target date.</param>
    /// <param name="milestone">The optional milestone reference.</param>
    /// <returns>The input.</returns>
    public static BillingPlanItemInput Percent(string name, decimal percentage, DateOnly date, Guid? milestone = null) =>
        new(new Optional<string?>(name), new Optional<decimal?>(percentage), default, new Optional<DateOnly?>(date), new Optional<Guid?>(milestone));

    /// <summary>
    /// Builds an item input stating an amount.
    /// </summary>
    /// <param name="name">The milestone name.</param>
    /// <param name="amount">The net amount.</param>
    /// <param name="date">The target date.</param>
    /// <returns>The input.</returns>
    public static BillingPlanItemInput Fixed(string name, decimal amount, DateOnly date) =>
        new(new Optional<string?>(name), default, new Optional<decimal?>(amount), new Optional<DateOnly?>(date), default);

    /// <summary>
    /// Gets a date relative to the day of the tenant calendar.
    /// </summary>
    /// <param name="offsetDays">The number of days from today.</param>
    /// <returns>The date.</returns>
    public static DateOnly Day(int offsetDays) => SalesFixtures.Today.AddDays(offsetDays);

    /// <summary>
    /// Adds an order of one 22% line worth 1000 net (and an optional 10% line worth 500 net).
    /// </summary>
    /// <param name="status">The order status.</param>
    /// <param name="reducedRateLine">Whether a second line at a reduced rate is added.</param>
    /// <returns>The order.</returns>
    public SalesOrder AddBillableOrder(string status = SalesOrderStatus.Confirmed, bool reducedRateLine = false)
    {
        var order = Sales.AddOrder(status: status);
        _ = Sales.AddItem(order, "Standard", 0, quantity: 1m, unitPrice: 1000m, taxRate: 22m);
        if (reducedRateLine)
        {
            _ = Sales.AddItem(order, "Reduced", 1, quantity: 1m, unitPrice: 500m, taxRate: 10m);
        }

        return order;
    }

    /// <summary>
    /// Adds an active plan for an order with its pending items.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="amounts">The net amounts and the target day offsets of the items.</param>
    /// <returns>The plan and its items.</returns>
    public (BillingSchedule Plan, IReadOnlyList<BillingScheduleItem> Items) AddPlan(SalesOrder order, params (decimal Amount, int DayOffset)[] amounts)
    {
        ArgumentNullException.ThrowIfNull(order);
        var plan = new BillingSchedule(order.ContactId, order.Id, "BP-2026-9" + Plans.Items.Count.ToString(CultureInfo.InvariantCulture), order.Currency);
        plan.AssignTenant(Sales.TenantId);
        plan.StampCreated(SalesFixtures.Now.AddMinutes(Plans.Items.Count), by: null);
        var days = amounts.Select(a => Day(a.DayOffset)).Order().ToList();
        plan.Plan(amounts.Sum(a => a.Amount), days[0], days[^1]);
        Plans.Items.Add(plan);
        var items = new List<BillingScheduleItem>();
        for (var index = 0; index < amounts.Length; index++)
        {
            var item = new BillingScheduleItem(plan.Id, "Milestone " + (index + 1).ToString(CultureInfo.InvariantCulture), amounts[index].Amount, Day(amounts[index].DayOffset));
            item.AssignTenant(Sales.TenantId);
            Items.Items.Add(item);
            items.Add(item);
        }

        return (plan, items);
    }

    /// <summary>
    /// Creates the handler of the plan creation.
    /// </summary>
    /// <returns>The handler.</returns>
    public CreateBillingPlanCommandHandler CreateHandler() => new(Builder, Assembler, Sales.UnitOfWork.Object);

    /// <summary>
    /// Creates the handler of the plan cancellation.
    /// </summary>
    /// <returns>The handler.</returns>
    public CancelBillingPlanCommandHandler CancelHandler() => new(Plans, Items, Assembler, Sales.UnitOfWork.Object);

    /// <summary>
    /// Creates the handler of the plan detail.
    /// </summary>
    /// <returns>The handler.</returns>
    public GetBillingPlanQueryHandler GetHandler() => new(Plans, Assembler);

    /// <summary>
    /// Creates the handler of the plan list.
    /// </summary>
    /// <returns>The handler.</returns>
    public ListBillingPlansQueryHandler ListHandler() => new(Plans, Items, new GridQuery(new FakeQueryExecutor()), Mapper);

    /// <summary>
    /// Creates the handler of the invoicing of a plan item.
    /// </summary>
    /// <returns>The handler.</returns>
    public InvoiceBillingPlanItemCommandHandler InvoiceHandler() => new(Invoicer);

    /// <summary>
    /// Creates the handler of the run of the due items.
    /// </summary>
    /// <returns>The handler.</returns>
    public RunBillingPlansCommandHandler RunHandler() => new(Plans, Items, Invoicer);
}
