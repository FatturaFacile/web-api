// <copyright file="SalesOrderInvoicerPartialBillingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class SalesOrderInvoicerPartialBillingTests
{
    private readonly InvoiceHarness _invoices = new();

    private SalesOrderHarness Sales => _invoices.Sales;

    [Fact]
    public async Task Partial_BillsOnlyTheRequestedQuantityAndLeavesTheOrderPartiallyBilled()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        var first = Sales.AddItem(order, "A", 0, quantity: 10m, unitPrice: 10m);
        var second = Sales.AddItem(order, "B", 1, quantity: 2m, unitPrice: 5m);

        var dto = await _invoices.OrderInvoicer.InvoiceAsync(order.Id, BillingOverrides.None, [new RequestedOrderLine(first.Id, 4m)], CancellationToken.None);

        Assert.Equal(40m, dto.TotalNet);
        Assert.Equal((4m, 0m), (first.QuantityInvoiced, second.QuantityInvoiced));
        Assert.Equal(SalesOrder.BillingPartiallyBilled, order.BillingStatus);
        var item = Assert.Single(_invoices.InvoiceItems.Added);
        Assert.Equal((4m, 10m, "A"), (item.Quantity, item.UnitPrice, item.Description));
    }

    [Fact]
    public async Task Partial_ASecondRequestCanBillTheRest()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        var line = Sales.AddItem(order, "A", 0, quantity: 10m, unitPrice: 10m, invoiced: 4m);

        _ = await _invoices.OrderInvoicer.InvoiceAsync(order.Id, BillingOverrides.None, [new RequestedOrderLine(line.Id, 6m)], CancellationToken.None);

        Assert.Equal(10m, line.QuantityInvoiced);
        Assert.Equal(SalesOrder.BillingBilled, order.BillingStatus);
    }

    [Fact]
    public async Task Partial_TheDownPaymentsAreNotDeductedWhenTheInvoiceDoesNotCloseTheOrder()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        var line = Sales.AddItem(order, "A", 0, quantity: 10m, unitPrice: 10m);
        AddDeposit(order, 30m);

        var dto = await _invoices.OrderInvoicer.InvoiceAsync(order.Id, BillingOverrides.None, [new RequestedOrderLine(line.Id, 4m)], CancellationToken.None);

        Assert.Equal(40m, dto.TotalNet);
        Assert.Single(_invoices.InvoiceItems.Added, i => i.InvoiceId == dto.Id);
    }

    [Fact]
    public async Task Partial_TheDownPaymentsAreDeductedWhenTheInvoiceClosesTheOrder()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        var line = Sales.AddItem(order, "A", 0, quantity: 10m, unitPrice: 10m, invoiced: 4m);
        AddDeposit(order, 30m);

        var dto = await _invoices.OrderInvoicer.InvoiceAsync(order.Id, BillingOverrides.None, [new RequestedOrderLine(line.Id, 6m)], CancellationToken.None);

        Assert.Equal(30m, dto.TotalNet);
        var deduction = _invoices.InvoiceItems.Added.Single(i => i.UnitPrice < 0m);
        Assert.Equal(-30m, deduction.UnitPrice);
    }

    [Fact]
    public async Task Partial_RequestsOnTheSameLineAccumulate()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        var line = Sales.AddItem(order, "A", 0, quantity: 5m, unitPrice: 10m);
        AddDeposit(order, 20m);

        var dto = await _invoices.OrderInvoicer.InvoiceAsync(order.Id, BillingOverrides.None, [new RequestedOrderLine(line.Id, 2m), new RequestedOrderLine(line.Id, 3m)], CancellationToken.None);

        Assert.Equal(5m, line.QuantityInvoiced);
        Assert.Equal(30m, dto.TotalNet);
        Assert.Equal(SalesOrder.BillingBilled, order.BillingStatus);
    }

    [Fact]
    public async Task Partial_RequestsOnTheSameLineCannotExceedTheOpenQuantityTogether()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        var line = Sales.AddItem(order, "A", 0, quantity: 5m, unitPrice: 10m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _invoices.OrderInvoicer.InvoiceAsync(order.Id, BillingOverrides.None, [new RequestedOrderLine(line.Id, 3m), new RequestedOrderLine(line.Id, 3m)], CancellationToken.None));

        Assert.Equal(["The quantity exceeds what is still to be invoiced on the order line."], error.Errors["lines.1.quantity"]);
        Assert.Empty(_invoices.Invoices.Added);
        Assert.Equal(0m, line.QuantityInvoiced);
    }

    [Fact]
    public async Task Partial_ALineOfAnotherOrderIsRefused()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = Sales.AddItem(order, "A", 0, quantity: 5m, unitPrice: 10m);
        var other = Sales.AddOrder("SO-2026-0002", SalesOrderStatus.Confirmed);
        var foreign = Sales.AddItem(other, "Z", 0, quantity: 5m, unitPrice: 10m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _invoices.OrderInvoicer.InvoiceAsync(order.Id, BillingOverrides.None, [new RequestedOrderLine(foreign.Id, 1m)], CancellationToken.None));

        Assert.Equal(["This line does not belong to the order."], error.Errors["lines.0.sales_order_item_id"]);
    }

    [Fact]
    public async Task Partial_EveryWrongLineIsReported()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        var line = Sales.AddItem(order, "A", 0, quantity: 5m, unitPrice: 10m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _invoices.OrderInvoicer.InvoiceAsync(
                order.Id,
                BillingOverrides.None,
                [new RequestedOrderLine(Guid.NewGuid(), 1m), new RequestedOrderLine(line.Id, 6m), new RequestedOrderLine(line.Id, 1m)],
                CancellationToken.None));

        Assert.Equal(["lines.0.sales_order_item_id", "lines.1.quantity"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Partial_AnOrderInvoicedByAnActiveBillingPlanIsRefused()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = Sales.AddItem(order, "A", 0, quantity: 5m, unitPrice: 10m);
        AddPlan(order, cancelled: false);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.OrderInvoicer.InvoiceAsync(order.Id, CancellationToken.None));

        Assert.Equal(["The order is invoiced by its billing plan."], error.Errors[SalesOrderInvoicer.OrderField]);
        Assert.Empty(_invoices.Invoices.Added);
    }

    [Fact]
    public async Task Partial_ACancelledBillingPlanDoesNotBlockTheInvoice()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = Sales.AddItem(order, "A", 0, quantity: 5m, unitPrice: 10m);
        AddPlan(order, cancelled: true);

        var dto = await _invoices.OrderInvoicer.InvoiceAsync(order.Id, CancellationToken.None);

        Assert.Equal(50m, dto.TotalNet);
    }

    [Fact]
    public async Task Overrides_AreAppliedToTheInvoice()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 10m);
        var overrides = new BillingOverrides
        {
            Date = new Optional<DateOnly?>(new DateOnly(2026, 7, 1)),
            DueDate = new Optional<DateOnly?>(new DateOnly(2026, 8, 31)),
            Notes = new Optional<string?>("Custom"),
            PaymentMethod = new Optional<string?>("MP01"),
            PaymentTerms = new Optional<string?>("TP01"),
            BankName = new Optional<string?>("Bank"),
            BankIban = new Optional<string?>("CH9300762011623852957"),
        };

        var dto = await _invoices.OrderInvoicer.InvoiceAsync(order.Id, overrides, requested: null, CancellationToken.None);

        Assert.Equal((new DateOnly(2026, 7, 1), new DateOnly(2026, 8, 31), "Custom"), (dto.Date, dto.DueDate, dto.Notes));
        Assert.Equal(("MP01", "TP01", "Bank", "CH9300762011623852957"), (dto.PaymentMethod, dto.PaymentTerms, dto.BankName, dto.BankIban));
    }

    [Fact]
    public async Task Overrides_AreAppliedToTheDownPaymentToo()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 100m);
        var overrides = new BillingOverrides { Notes = new Optional<string?>("Deposit notes"), DueDate = new Optional<DateOnly?>(new DateOnly(2026, 12, 1)) };

        var dto = await _invoices.OrderInvoicer.DepositAsync(order.Id, 50m, amount: null, overrides, CancellationToken.None);

        Assert.Equal((50m, "Deposit notes", new DateOnly(2026, 12, 1)), (dto.TotalNet, dto.Notes, dto.DueDate));
    }

    [Fact]
    public async Task Deposit_AFixedAmountIsSplitAndDescribedWithoutPercentage()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 100m, taxRate: 22m);

        var dto = await _invoices.OrderInvoicer.DepositAsync(order.Id, percentage: null, 25m, BillingOverrides.None, CancellationToken.None);

        Assert.True(dto.IsDeposit);
        Assert.Equal(25m, dto.TotalNet);
        var line = Assert.Single(_invoices.InvoiceItems.Added);
        Assert.Equal($"Down payment for order {order.OrderNumber}", line.Description);
    }

    [Fact]
    public async Task Deposit_AFixedAmountBeyondTheOrderNetIsRefusedOnTheAmountField()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 100m);
        AddDeposit(order, 80m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _invoices.OrderInvoicer.DepositAsync(order.Id, percentage: null, 30m, BillingOverrides.None, CancellationToken.None));

        Assert.Equal(["amount"], error.Errors.Keys);
    }

    [Fact]
    public async Task Deposit_ExactlyTheOrderNetIsAllowed()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 100m);
        AddDeposit(order, 80m);

        var dto = await _invoices.OrderInvoicer.DepositAsync(order.Id, percentage: null, 20m, BillingOverrides.None, CancellationToken.None);

        Assert.Equal(20m, dto.TotalNet);
    }

    [Fact]
    public async Task Currency_AnOrderInAForeignCurrencyIsInvoicedAtTheFrozenRate()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed, currency: "CHF");
        _ = Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 10m);
        _ = _invoices.AddRate("CHF", "EUR", SalesFixtures.Today, 1.05m);

        var dto = await _invoices.OrderInvoicer.InvoiceAsync(order.Id, CancellationToken.None);

        Assert.Equal(("CHF", 1.05m, InvoiceExchangeRateSources.Service), (dto.Currency, dto.ExchangeRate, dto.ExchangeRateSource));
    }

    [Fact]
    public async Task Currency_WithoutTheRateNothingIsInvoiced()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed, currency: "CHF");
        var line = Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 10m);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.OrderInvoicer.InvoiceAsync(order.Id, CancellationToken.None));

        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
        Assert.Empty(_invoices.Invoices.Added);
        Assert.Equal(0m, line.QuantityInvoiced);
    }

    private void AddDeposit(SalesOrder order, decimal net)
    {
        var deposit = _invoices.AddInvoice("INV-D" + _invoices.Invoices.Items.Count.ToString(CultureInfo.InvariantCulture), posted: true);
        deposit.MarkDeposit();
        deposit.SetSources(null, order.Id, null, null, null);
        deposit.SetTotals(net, 0m, net, 0m, net);
        _ = _invoices.AddInvoiceItem(deposit, "Deposit", 0, unitPrice: net, taxRate: 0m);
    }

    private void AddPlan(SalesOrder order, bool cancelled)
    {
        var plan = new BillingSchedule(order.ContactId, order.Id, "BP-1", "EUR");
        plan.AssignTenant(Sales.TenantId);
        if (cancelled)
        {
            plan.Cancel();
        }

        _invoices.BillingPlans.Items.Add(plan);
    }
}
