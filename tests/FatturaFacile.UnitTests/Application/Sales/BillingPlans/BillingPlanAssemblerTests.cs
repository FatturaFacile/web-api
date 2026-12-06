// <copyright file="BillingPlanAssemblerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.BillingPlanHarness;

namespace FatturaFacile.UnitTests.Application.Sales.BillingPlans;

public sealed class BillingPlanAssemblerTests
{
    private readonly BillingPlanHarness _harness = new();

    [Fact]
    public Task AssembleAsync_NullPlan_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Assembler.AssembleAsync(null!, CancellationToken.None));

    [Fact]
    public void Assemble_NullArguments_Throw()
    {
        var (plan, _) = _harness.AddPlan(_harness.AddBillableOrder(), (1000m, 0));

        _ = Assert.Throws<ArgumentNullException>(() => _harness.Assembler.Assemble(null!, []));
        _ = Assert.Throws<ArgumentNullException>(() => _harness.Assembler.Assemble(plan, null!));
    }

    [Fact]
    public async Task AssembleAsync_MapsThePlanAndItsOwnItemsInTargetDateOrder()
    {
        var order = _harness.AddBillableOrder();
        var (plan, items) = _harness.AddPlan(order, (300m, 20), (200m, 5), (500m, 12));
        _ = _harness.AddPlan(_harness.AddBillableOrder(), (999m, 0));
        var milestone = Guid.NewGuid();
        items[1].SetOrigin(milestone, 20m);

        var dto = await _harness.Assembler.AssembleAsync(plan, CancellationToken.None);

        Assert.Equal((plan.Id, plan.ScheduleNumber, order.Id, order.ContactId, BillingPlanStatuses.Active, "EUR"), (dto.Id, dto.ScheduleNumber, dto.SalesOrderId, dto.CustomerId, dto.Status, dto.Currency));
        Assert.Equal((1000m, 0m, 1000m, Day(5), (DateOnly?)Day(20), (DateOnly?)Day(5)), (dto.TotalAmount, dto.BilledAmount, dto.RemainingAmount, dto.StartDate, dto.EndDate, dto.NextBillingDate));
        Assert.Equal([Day(5), Day(12), Day(20)], dto.Items.Select(i => i.TargetDate));
        Assert.Equal([200m, 500m, 300m], dto.Items.Select(i => i.Amount));
        var first = dto.Items[0];
        Assert.Equal((items[1].Id, "Milestone 2", (Guid?)milestone, 20m, BillingPlanStatuses.ItemPending, null, null), (first.Id, first.Name, first.MilestoneId, first.Percentage, first.Status, first.InvoiceId, first.InvoicedAt));
    }

    [Fact]
    public void Assemble_BreaksTiesOnTheDateByTheItemId()
    {
        var (plan, items) = _harness.AddPlan(_harness.AddBillableOrder(), (100m, 3), (100m, 3), (100m, 3));

        var dto = _harness.Assembler.Assemble(plan, items);

        Assert.Equal(items.Select(i => i.Id).Order(), dto.Items.Select(i => i.Id));
    }

    [Fact]
    public void Assemble_ShowsTheInvoiceOfAnInvoicedItem()
    {
        var (plan, items) = _harness.AddPlan(_harness.AddBillableOrder(), (100m, 3));
        var invoice = Guid.NewGuid();
        items[0].MarkInvoiced(invoice, SalesFixtures.Now);

        var dto = _harness.Assembler.Assemble(plan, items);

        Assert.Equal((BillingPlanStatuses.ItemInvoiced, (Guid?)invoice, (DateTime?)SalesFixtures.Now), (dto.Items[0].Status, dto.Items[0].InvoiceId, dto.Items[0].InvoicedAt));
    }

    [Fact]
    public void Assemble_APlanWithoutRows_HasNoItems()
    {
        var (plan, _) = _harness.AddPlan(_harness.AddBillableOrder(), (100m, 3));

        var dto = _harness.Assembler.Assemble(plan, []);

        Assert.Empty(dto.Items);
    }
}
