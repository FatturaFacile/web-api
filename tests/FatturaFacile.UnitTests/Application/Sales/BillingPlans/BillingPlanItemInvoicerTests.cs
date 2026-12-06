// <copyright file="BillingPlanItemInvoicerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Settings;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.BillingPlanHarness;

namespace FatturaFacile.UnitTests.Application.Sales.BillingPlans;

public sealed class BillingPlanItemInvoicerTests
{
    private readonly BillingPlanHarness _harness = new();

    [Fact]
    public Task Invoice_NullOverrides_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Invoicer.InvoiceAsync(Guid.NewGuid(), Guid.NewGuid(), null!, CancellationToken.None));

    [Fact]
    public Task Invoice_AnUnknownPlan_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Invoicer.InvoiceAsync(Guid.NewGuid(), Guid.NewGuid(), BillingOverrides.None, CancellationToken.None));

    [Fact]
    public async Task Invoice_AnItemOfAnotherPlan_IsNotFound()
    {
        var order = _harness.AddBillableOrder();
        var (plan, _) = _harness.AddPlan(order, (1000m, 0));
        var (_, otherItems) = _harness.AddPlan(_harness.AddBillableOrder(), (500m, 0));

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Invoicer.InvoiceAsync(plan.Id, otherItems[0].Id, BillingOverrides.None, CancellationToken.None));
    }

    [Fact]
    public async Task Invoice_AnUnknownItem_IsNotFound()
    {
        var (plan, _) = _harness.AddPlan(_harness.AddBillableOrder(), (1000m, 0));

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Invoicer.InvoiceAsync(plan.Id, Guid.NewGuid(), BillingOverrides.None, CancellationToken.None));
    }

    [Theory]
    [InlineData(BillingPlanStatuses.Cancelled)]
    [InlineData(BillingPlanStatuses.Completed)]
    public async Task Invoice_APlanThatIsNotActive_IsRefused(string status)
    {
        var (plan, items) = _harness.AddPlan(_harness.AddBillableOrder(), (1000m, 0));
        if (string.Equals(status, BillingPlanStatuses.Cancelled, StringComparison.Ordinal))
        {
            plan.Cancel();
        }
        else
        {
            plan.RecordBilling(1000m, nextTargetDate: null);
        }

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None));

        Assert.Contains("This billing plan item cannot be invoiced.", error.Errors[BillingPlanItemInvoicer.ItemField]);
        Assert.Empty(_harness.Invoices.Invoices.Added);
    }

    [Theory]
    [InlineData("invoiced")]
    [InlineData("cancelled")]
    public async Task Invoice_AnItemThatIsNotPending_IsRefused(string state)
    {
        var (plan, items) = _harness.AddPlan(_harness.AddBillableOrder(), (600m, 0), (400m, 5));
        if (string.Equals(state, "invoiced", StringComparison.Ordinal))
        {
            items[0].MarkInvoiced(Guid.NewGuid(), DateTime.UtcNow);
        }
        else
        {
            items[0].Cancel();
        }

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None));

        Assert.Contains("This billing plan item cannot be invoiced.", error.Errors[BillingPlanItemInvoicer.ItemField]);
    }

    [Theory]
    [InlineData(SalesOrderStatus.Cancelled)]
    [InlineData(SalesOrderStatus.Rejected)]
    public async Task Invoice_ACancelledOrRejectedOrder_IsRefused(string status)
    {
        var order = _harness.AddBillableOrder(status);
        var (plan, items) = _harness.AddPlan(order, (1000m, 0));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None));

        Assert.Contains("A cancelled order cannot be invoiced.", error.Errors[SalesOrderInvoicer.OrderField]);
        Assert.Empty(_harness.Invoices.Invoices.Added);
    }

    [Fact]
    public async Task Invoice_AMissingOrder_IsNotFound()
    {
        var order = _harness.AddBillableOrder();
        var (plan, items) = _harness.AddPlan(order, (1000m, 0));
        _ = _harness.Sales.Orders.Items.Remove(order);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None));
    }

    [Fact]
    public async Task Invoice_AnItemOfASingleRateOrder_IssuesAPostedInvoiceForItsAmount()
    {
        var order = _harness.AddBillableOrder();
        var (plan, items) = _harness.AddPlan(order, (600m, 0), (400m, 30));

        var dto = await _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None);

        var invoice = Assert.Single(_harness.Invoices.Invoices.Added);
        Assert.Equal((dto.Id, order.Id, 600m, order.ContactId), (invoice.Id, invoice.SalesOrderId, invoice.TotalNet, invoice.ContactId));
        Assert.Equal((InvoiceTypes.Standard, "EUR", SalesFixtures.Today, (DateOnly?)SalesFixtures.Today.AddDays(30)), (invoice.InvoiceType, invoice.Currency, invoice.Date, invoice.DueDate));
        Assert.Equal((SalesOrderInvoicer.DefaultPaymentMethod, SalesOrderInvoicer.DefaultPaymentTerms, null), (invoice.PaymentMethod, invoice.PaymentTerms, invoice.Notes));
        var line = Assert.Single(_harness.Invoices.InvoiceItems.Added);
        Assert.Equal(($"Milestone 1 - order {order.OrderNumber}", 1m, 600m, 22m), (line.Description, line.Quantity, line.UnitPrice, line.TaxRate));
        _harness.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Invoice, invoice.Id, "invoiced_from_billing_plan", It.Is<IReadOnlyDictionary<string, object?>?>(d => (Guid)d!["source_id"]! == plan.Id), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Invoice_MarksTheItemInvoicedWithTheInvoiceAndTheTime()
    {
        var (plan, items) = _harness.AddPlan(_harness.AddBillableOrder(), (600m, 0), (400m, 30));

        var dto = await _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None);

        Assert.Equal((BillingPlanStatuses.ItemInvoiced, (Guid?)dto.Id, (DateTime?)DeliveryNoteHarness.LocalNow), (items[0].Status, items[0].InvoiceId, items[0].InvoicedAt));
        Assert.Equal(BillingPlanStatuses.ItemPending, items[1].Status);
    }

    [Fact]
    public async Task Invoice_WithItemsLeft_KeepsThePlanActiveAndTheOrderPartiallyBilled()
    {
        var order = _harness.AddBillableOrder();
        var (plan, items) = _harness.AddPlan(order, (300m, 0), (300m, 30), (400m, 10));

        _ = await _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None);

        Assert.Equal((BillingPlanStatuses.Active, 300m, 700m, (DateOnly?)Day(10)), (plan.Status, plan.BilledAmount, plan.RemainingAmount, plan.NextBillingDate));
        Assert.Equal(SalesOrder.BillingPartiallyBilled, order.BillingStatus);
    }

    [Fact]
    public async Task Invoice_TheLastPendingItem_CompletesThePlanAndBillsTheOrder()
    {
        var order = _harness.AddBillableOrder();
        var (plan, items) = _harness.AddPlan(order, (600m, 0), (400m, 30));

        _ = await _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None);
        _ = await _harness.Invoicer.InvoiceAsync(plan.Id, items[1].Id, BillingOverrides.None, CancellationToken.None);

        Assert.Equal((BillingPlanStatuses.Completed, 1000m, 0m, null), (plan.Status, plan.BilledAmount, plan.RemainingAmount, plan.NextBillingDate));
        Assert.Equal(SalesOrder.BillingBilled, order.BillingStatus);
        Assert.Equal(2, _harness.Invoices.Invoices.Added.Count);
    }

    [Fact]
    public async Task Invoice_ACancelledSiblingDoesNotBlockTheCompletion()
    {
        var order = _harness.AddBillableOrder();
        var (plan, items) = _harness.AddPlan(order, (600m, 0), (400m, 30));
        items[1].Cancel();

        _ = await _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None);

        Assert.Equal((BillingPlanStatuses.Completed, 600m), (plan.Status, plan.BilledAmount));
        Assert.Equal(SalesOrder.BillingBilled, order.BillingStatus);
    }

    [Fact]
    public async Task Invoice_SplitsTheAmountOverTheTaxRatesOfTheOrder()
    {
        var order = _harness.AddBillableOrder(reducedRateLine: true);
        var (plan, items) = _harness.AddPlan(order, (300m, 0), (1200m, 30));

        _ = await _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None);

        var invoice = Assert.Single(_harness.Invoices.Invoices.Added);
        Assert.Equal(300m, invoice.TotalNet);
        var lines = _harness.Invoices.InvoiceItems.Added;
        Assert.Equal([200m, 100m], lines.Select(l => l.UnitPrice));
        Assert.Equal([22m, 10m], lines.Select(l => l.TaxRate));
        Assert.All(lines, l => Assert.Equal($"Milestone 1 - order {order.OrderNumber}", l.Description));
    }

    [Fact]
    public async Task Invoice_TheLastRateAbsorbsTheRounding()
    {
        var order = _harness.AddBillableOrder(reducedRateLine: true);
        var (plan, items) = _harness.AddPlan(order, (100m, 0), (1400m, 30));

        _ = await _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None);

        var lines = _harness.Invoices.InvoiceItems.Added;
        Assert.Equal([66.67m, 33.33m], lines.Select(l => l.UnitPrice));
        Assert.Equal(100m, lines.Sum(l => l.UnitPrice));
    }

    [Fact]
    public async Task Invoice_AppliesTheOverridesToTheInvoice()
    {
        var (plan, items) = _harness.AddPlan(_harness.AddBillableOrder(), (1000m, 0));
        var overrides = new BillingOverrides
        {
            Date = new Optional<DateOnly?>(Day(2)),
            DueDate = new Optional<DateOnly?>(Day(40)),
            Notes = new Optional<string?>("Milestone invoice"),
            PaymentMethod = new Optional<string?>("MP05"),
            PaymentTerms = new Optional<string?>("TP02"),
            BankName = new Optional<string?>("Bank"),
            BankIban = new Optional<string?>("CH9300762011623852957"),
        };

        _ = await _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, overrides, CancellationToken.None);

        var invoice = Assert.Single(_harness.Invoices.Invoices.Added);
        Assert.Equal((Day(2), (DateOnly?)Day(40), "Milestone invoice"), (invoice.Date, invoice.DueDate, invoice.Notes));
        Assert.Equal(("MP05", "TP02", "Bank", "CH9300762011623852957"), (invoice.PaymentMethod, invoice.PaymentTerms, invoice.BankName, invoice.BankIban));
    }

    [Fact]
    public async Task Invoice_AForeignCurrencyOrderWithoutARate_IsRefusedAndNothingChanges()
    {
        var (order, plan, items) = AddForeignPlan();

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None));

        Assert.Equal("exchange_rate_missing", error.Code);
        Assert.Empty(_harness.Invoices.Invoices.Added);
        Assert.Equal((BillingPlanStatuses.ItemPending, SalesOrder.BillingUnbilled), (items[0].Status, order.BillingStatus));
    }

    [Fact]
    public async Task Invoice_AForeignCurrencyOrderWithARate_FreezesTheRateOnTheInvoice()
    {
        var (_, plan, items) = AddForeignPlan();
        var rate = new ExchangeRate("CHF", "EUR", SalesFixtures.Today.AddDays(-1), 1.05m);
        rate.AssignTenant(_harness.Sales.TenantId);
        _harness.Invoices.ExchangeRates.Items.Add(rate);

        _ = await _harness.Invoicer.InvoiceAsync(plan.Id, items[0].Id, BillingOverrides.None, CancellationToken.None);

        var invoice = Assert.Single(_harness.Invoices.Invoices.Added);
        Assert.Equal(("CHF", 1.05m), (invoice.Currency, invoice.ExchangeRate));
    }

    private (SalesOrder Order, BillingSchedule Plan, IReadOnlyList<BillingScheduleItem> Items) AddForeignPlan()
    {
        var order = new SalesOrder(Guid.NewGuid(), "SO-2026-0900", SalesFixtures.Today, "CHF");
        order.ChangeStatus(SalesOrderStatus.Confirmed);
        order.AssignTenant(_harness.Sales.TenantId);
        order.StampCreated(SalesFixtures.Now, by: null);
        _harness.Sales.Orders.Items.Add(order);
        _ = _harness.Sales.AddItem(order, "Swiss", 0, quantity: 1m, unitPrice: 1000m, taxRate: 8.1m);
        var (plan, items) = _harness.AddPlan(order, (500m, 0));
        return (order, plan, items);
    }
}
