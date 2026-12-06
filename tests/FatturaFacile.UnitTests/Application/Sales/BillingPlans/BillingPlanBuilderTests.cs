// <copyright file="BillingPlanBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.BillingPlanHarness;

namespace FatturaFacile.UnitTests.Application.Sales.BillingPlans;

public sealed class BillingPlanBuilderTests
{
    private readonly BillingPlanHarness _harness = new();

    [Fact]
    public Task Build_NullInputs_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Builder.BuildAsync(Guid.NewGuid(), null!, CancellationToken.None));

    [Fact]
    public Task Build_AnUnknownOrder_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Builder.BuildAsync(Guid.NewGuid(), [Percent("A", 50m, Day(1))], CancellationToken.None));

    [Theory]
    [InlineData(SalesOrderStatus.Cancelled)]
    [InlineData(SalesOrderStatus.Rejected)]
    public async Task Build_ACancelledOrRejectedOrder_IsRefused(string status)
    {
        var order = _harness.AddBillableOrder(status);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Builder.BuildAsync(order.Id, [Percent("A", 50m, Day(1))], CancellationToken.None));

        Assert.Contains("A cancelled order cannot be invoiced.", error.Errors[SalesOrderInvoicer.OrderField]);
        Assert.Empty(_harness.Plans.Added);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Build_AnOrderAlreadyBilled_IsRefused(bool fullyBilled)
    {
        var order = _harness.AddBillableOrder();
        order.RecordPlanBilling(fullyBilled);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Builder.BuildAsync(order.Id, [Percent("A", 50m, Day(1))], CancellationToken.None));

        Assert.Contains("Part of the order is already invoiced: it cannot get a billing plan.", error.Errors[BillingPlanBuilder.OrderField]);
    }

    [Fact]
    public async Task Build_AnOrderWithAnActivePlan_IsRefused()
    {
        var order = _harness.AddBillableOrder();
        _ = _harness.AddPlan(order, (1000m, 5));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Builder.BuildAsync(order.Id, [Percent("A", 50m, Day(1))], CancellationToken.None));

        Assert.Contains("The order already has an active billing plan.", error.Errors[BillingPlanBuilder.OrderField]);
    }

    [Fact]
    public async Task Build_AnOrderWhoseOnlyPlanIsCancelled_GetsANewPlan()
    {
        var order = _harness.AddBillableOrder();
        var (old, _) = _harness.AddPlan(order, (1000m, 5));
        old.Cancel();

        var (plan, items) = await _harness.Builder.BuildAsync(order.Id, [Percent("A", 50m, Day(1))], CancellationToken.None);

        Assert.Equal(BillingPlanStatuses.Active, plan.Status);
        _ = Assert.Single(items);
        Assert.Equal(2, _harness.Plans.Items.Count);
    }

    [Fact]
    public async Task Build_ByPercentage_TakesTheShareOfTheNetTotalOfAllTheTaxRates()
    {
        var order = _harness.AddBillableOrder(reducedRateLine: true);

        var (plan, items) = await _harness.Builder.BuildAsync(order.Id, [Percent("Kick-off", 20m, Day(10)), Percent("Delivery", 80m, Day(40))], CancellationToken.None);

        Assert.Equal([300m, 1200m], items.Select(i => i.Amount));
        Assert.Equal(1500m, plan.TotalAmount);
    }

    [Fact]
    public async Task Build_ByPercentage_RoundsTheAmountAndTheStoredPercentage()
    {
        var order = _harness.AddBillableOrder();
        var milestone = Guid.NewGuid();

        var (plan, items) = await _harness.Builder.BuildAsync(order.Id, [Percent(" Kick-off ", 33.333m, Day(10), milestone)], CancellationToken.None);

        var item = Assert.Single(items);
        Assert.Equal((333.33m, 33.33m, "Kick-off", (Guid?)milestone), (item.Amount, item.Percentage, item.MilestoneName, item.MilestoneId));
        Assert.Equal(333.33m, plan.TotalAmount);
    }

    [Fact]
    public async Task Build_ByAmount_KeepsTheAmountWithoutAPercentage()
    {
        var order = _harness.AddBillableOrder();

        var (plan, items) = await _harness.Builder.BuildAsync(order.Id, [Fixed("Advance", 400m, Day(3)), Fixed("Balance", 600m, Day(30))], CancellationToken.None);

        Assert.Equal([400m, 600m], items.Select(i => i.Amount));
        Assert.All(items, i => Assert.Null(i.Percentage));
        Assert.All(items, i => Assert.Null(i.MilestoneId));
        Assert.Equal(1000m, plan.TotalAmount);
    }

    [Fact]
    public async Task Build_AnItemStatingBoth_UsesTheAmountAndRecordsThePercentage()
    {
        var order = _harness.AddBillableOrder();
        var input = new BillingPlanItemInput(new Optional<string?>("Mixed"), new Optional<decimal?>(10m), new Optional<decimal?>(250m), new Optional<DateOnly?>(Day(2)), default);

        var (_, items) = await _harness.Builder.BuildAsync(order.Id, [input], CancellationToken.None);

        var item = Assert.Single(items);
        Assert.Equal((250m, 10m), (item.Amount, item.Percentage));
    }

    [Fact]
    public async Task Build_TheWholeNetTotal_IsAllowed()
    {
        var order = _harness.AddBillableOrder();

        var (plan, _) = await _harness.Builder.BuildAsync(order.Id, [Percent("A", 40m, Day(1)), Fixed("B", 600m, Day(2))], CancellationToken.None);

        Assert.Equal(1000m, plan.TotalAmount);
        Assert.Equal(0m, plan.BilledAmount);
        Assert.Equal(1000m, plan.RemainingAmount);
    }

    [Fact]
    public async Task Build_BeyondTheNetTotal_IsRefused()
    {
        var order = _harness.AddBillableOrder();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Builder.BuildAsync(order.Id, [Percent("A", 60m, Day(1)), Percent("B", 50m, Day(2))], CancellationToken.None));

        Assert.Contains("The billing plan exceeds the net total of the order.", error.Errors["items"]);
        Assert.Empty(_harness.Plans.Added);
        Assert.Empty(_harness.Items.Added);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(1, -5)]
    public async Task Build_ANonPositiveItem_IsRefusedWithItsPosition(int position, int amount)
    {
        var order = _harness.AddBillableOrder();
        var inputs = new List<BillingPlanItemInput> { Fixed("Fine", 10m, Day(1)), Fixed("Fine too", 10m, Day(1)) };
        inputs[position] = Fixed("Bad", amount, Day(1));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Builder.BuildAsync(order.Id, inputs, CancellationToken.None));

        Assert.Contains("Every billing plan item must have a positive amount.", error.Errors[string.Create(CultureInfo.InvariantCulture, $"items.{position}.amount")]);
    }

    [Fact]
    public async Task Build_AShareThatRoundsToNothing_IsRefused()
    {
        var order = _harness.AddBillableOrder();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Builder.BuildAsync(order.Id, [Percent("Tiny", 0.0001m, Day(1))], CancellationToken.None));

        Assert.Contains("items.0.amount", error.Errors.Keys);
    }

    [Fact]
    public async Task Build_AnItemWithoutAShare_IsRefused()
    {
        var order = _harness.AddBillableOrder();
        var empty = new BillingPlanItemInput(new Optional<string?>("Empty"), default, default, new Optional<DateOnly?>(Day(1)), default);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Builder.BuildAsync(order.Id, [empty], CancellationToken.None));

        Assert.Contains("items.0.amount", error.Errors.Keys);
    }

    [Fact]
    public async Task Build_NumbersThePlansOfTheYearInSequence()
    {
        var first = _harness.AddBillableOrder();
        var second = _harness.AddBillableOrder();

        var (one, _) = await _harness.Builder.BuildAsync(first.Id, [Percent("A", 10m, Day(1))], CancellationToken.None);
        var (two, _) = await _harness.Builder.BuildAsync(second.Id, [Percent("A", 10m, Day(1))], CancellationToken.None);

        Assert.Equal(("BP-2026-0001", "BP-2026-0002"), (one.ScheduleNumber, two.ScheduleNumber));
        _harness.Sales.Sequence.Verify(s => s.NextAsync(DocumentTypes.BillingPlan, SalesFixtures.Today.Year, It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Build_TheWindowOfThePlanSpansTheEarliestAndTheLatestTargetDate()
    {
        var order = _harness.AddBillableOrder();

        var (plan, items) = await _harness.Builder.BuildAsync(order.Id, [Percent("Late", 30m, Day(60)), Percent("Early", 30m, Day(5)), Percent("Middle", 40m, Day(20))], CancellationToken.None);

        Assert.Equal((Day(5), (DateOnly?)Day(60), (DateOnly?)Day(5)), (plan.StartDate, plan.EndDate, plan.NextBillingDate));
        Assert.Equal(["Late", "Early", "Middle"], items.Select(i => i.MilestoneName));
        Assert.Equal([Day(60), Day(5), Day(20)], items.Select(i => i.TargetDate));
    }

    [Fact]
    public async Task Build_CopiesTheOrderOntoTheNewActivePlanAndPersistsEverything()
    {
        var order = _harness.AddBillableOrder();

        var (plan, items) = await _harness.Builder.BuildAsync(order.Id, [Percent("A", 50m, Day(1)), Percent("B", 50m, Day(2))], CancellationToken.None);

        Assert.Equal((order.ContactId, order.Id, order.Currency, BillingPlanStatuses.Active), (plan.CustomerId, plan.SalesOrderId, plan.Currency, plan.Status));
        Assert.Same(plan, Assert.Single(_harness.Plans.Added));
        Assert.Equal(items.Select(i => i.Id), _harness.Items.Added.Select(i => i.Id));
        Assert.All(items, i => Assert.Equal((plan.Id, BillingPlanStatuses.ItemPending), (i.BillingScheduleId, i.Status)));
    }
}
