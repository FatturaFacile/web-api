// <copyright file="RunBillingPlansCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.BillingPlanHarness;

namespace FatturaFacile.UnitTests.Application.Sales.BillingPlans;

public sealed class RunBillingPlansCommandHandlerTests
{
    private readonly BillingPlanHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.RunHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_InvoicesTheDuePendingItemsOfTheActivePlansOnly()
    {
        var (active, activeItems) = _harness.AddPlan(_harness.AddBillableOrder(), (200m, -5), (300m, 0), (500m, 10));
        var (cancelled, _) = _harness.AddPlan(_harness.AddBillableOrder(), (100m, -20));
        cancelled.Cancel();
        var (done, doneItems) = _harness.AddPlan(_harness.AddBillableOrder(), (100m, -30), (100m, -2));
        doneItems[0].MarkInvoiced(Guid.NewGuid(), SalesFixtures.Now);
        doneItems[1].Cancel();

        var result = await Run(Day(0));

        Assert.Empty(result.Errors);
        Assert.Equal(2, result.Invoices.Count);
        Assert.Equal([200m, 300m], result.Invoices.Select(i => i.TotalNet));
        Assert.Equal([BillingPlanStatuses.ItemInvoiced, BillingPlanStatuses.ItemInvoiced, BillingPlanStatuses.ItemPending], activeItems.Select(i => i.Status));
        Assert.Equal((BillingPlanStatuses.Active, 500m, (DateOnly?)Day(10)), (active.Status, active.BilledAmount, active.NextBillingDate));
        Assert.Equal(BillingPlanStatuses.Cancelled, cancelled.Status);
        Assert.Equal(BillingPlanStatuses.Active, done.Status);
        Assert.Equal(2, _harness.Invoices.Invoices.Added.Count);
    }

    [Fact]
    public async Task Handle_TheLimitDateIsInclusive()
    {
        var (_, items) = _harness.AddPlan(_harness.AddBillableOrder(), (400m, 3), (600m, 4));

        var result = await Run(Day(3));

        _ = Assert.Single(result.Invoices);
        Assert.Equal([BillingPlanStatuses.ItemInvoiced, BillingPlanStatuses.ItemPending], items.Select(i => i.Status));
    }

    [Fact]
    public async Task Handle_WithNothingDue_ReturnsAnEmptyResult()
    {
        _ = _harness.AddPlan(_harness.AddBillableOrder(), (1000m, 5));

        var result = await Run(Day(0));

        Assert.Empty(result.Invoices);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task Handle_InvoicesTheOldestItemsFirstAndCompletesThePlans()
    {
        var order = _harness.AddBillableOrder();
        var (plan, _) = _harness.AddPlan(order, (700m, -1), (300m, -10));

        var result = await Run(Day(0));

        Assert.Equal([300m, 700m], result.Invoices.Select(i => i.TotalNet));
        Assert.Equal((BillingPlanStatuses.Completed, SalesOrder.BillingBilled), (plan.Status, order.BillingStatus));
    }

    [Fact]
    public async Task Handle_ReportsTheFailuresWithoutStoppingTheOtherItems()
    {
        var cancelledOrder = _harness.AddBillableOrder(SalesOrderStatus.Cancelled);
        var (badPlan, badItems) = _harness.AddPlan(cancelledOrder, (1000m, -9));
        var foreign = new SalesOrder(Guid.NewGuid(), "SO-2026-0900", SalesFixtures.Today, "CHF");
        foreign.AssignTenant(_harness.Sales.TenantId);
        _harness.Sales.Orders.Items.Add(foreign);
        _ = _harness.Sales.AddItem(foreign, "Swiss", 0, quantity: 1m, unitPrice: 1000m, taxRate: 8.1m);
        var (foreignPlan, foreignItems) = _harness.AddPlan(foreign, (500m, -8));
        var (goodPlan, goodItems) = _harness.AddPlan(_harness.AddBillableOrder(), (1000m, -7));

        var result = await Run(Day(0));

        var invoice = Assert.Single(result.Invoices);
        Assert.Equal(1000m, invoice.TotalNet);
        Assert.Equal(2, result.Errors.Count);
        var first = result.Errors[0];
        var second = result.Errors[1];
        Assert.Equal((badPlan.Id, badItems[0].Id, "A cancelled order cannot be invoiced."), (first.BillingPlanId, first.ItemId, first.Message));
        Assert.Equal((foreignPlan.Id, foreignItems[0].Id), (second.BillingPlanId, second.ItemId));
        Assert.Contains("No CHF/EUR exchange rate", second.Message, StringComparison.Ordinal);
        Assert.Equal(BillingPlanStatuses.ItemPending, badItems[0].Status);
        Assert.Equal(BillingPlanStatuses.ItemPending, foreignItems[0].Status);
        Assert.Equal((BillingPlanStatuses.ItemInvoiced, BillingPlanStatuses.Completed), (goodItems[0].Status, goodPlan.Status));
    }

    private Task<BillingPlanRunResultDto> Run(DateOnly upTo) =>
        _harness.RunHandler().Handle(new RunBillingPlansCommand { UpToDate = new Optional<DateOnly?>(upTo) }, CancellationToken.None);
}
