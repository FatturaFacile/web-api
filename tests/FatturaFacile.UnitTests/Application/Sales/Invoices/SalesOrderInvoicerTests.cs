// <copyright file="SalesOrderInvoicerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class SalesOrderInvoicerTests
{
    private readonly InvoiceHarness _invoices = new();

    private SalesOrderHarness Sales => _invoices.Sales;

    [Fact]
    public async Task Invoice_BillsTheOpenQuantitiesAndMarksTheOrderBilled()
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        order.SetIncoterm("DAP", "Zurich");
        var first = Sales.AddItem(order, "A", 0, quantity: 4m, unitPrice: 10m, invoiced: 1m);
        var second = Sales.AddItem(order, "B", 1, quantity: 2m, unitPrice: 5m);

        var dto = await _invoices.OrderInvoicer.InvoiceAsync(order.Id, CancellationToken.None);

        var invoice = Assert.Single(_invoices.Invoices.Added);
        Assert.Equal(dto.Id, invoice.Id);
        Assert.Equal(40m, invoice.TotalNet);
        Assert.Equal((order.Id, false), (invoice.SalesOrderId, invoice.IsDeposit));
        Assert.Equal("Generated from Sales Order " + order.OrderNumber, invoice.Notes);
        Assert.Equal((SalesOrderInvoicer.DefaultPaymentMethod, SalesOrderInvoicer.DefaultPaymentTerms), (invoice.PaymentMethod, invoice.PaymentTerms));
        Assert.Equal(("DAP", "Zurich"), (invoice.Incoterm, invoice.IncotermPlace));
        Assert.Equal((4m, 2m), (first.QuantityInvoiced, second.QuantityInvoiced));
        Assert.Equal(SalesOrder.BillingBilled, order.BillingStatus);
        Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Invoice, invoice.Id, "invoiced_from_order", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Invoice_UsesTheOrderNotesAndDeductsTheIssuedDownPayments()
    {
        var order = Sales.AddOrder();
        order.SetNotes("Order notes");
        _ = Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 100m, taxRate: 22m);
        var deposit = _invoices.AddInvoice("INV-D", posted: true);
        deposit.MarkDeposit();
        deposit.SetSources(null, order.Id, null, null, null);
        _ = _invoices.AddInvoiceItem(deposit, "Deposit", 0, unitPrice: 30m, taxRate: 22m);

        _ = await _invoices.OrderInvoicer.InvoiceAsync(order.Id, CancellationToken.None);

        var invoice = _invoices.Invoices.Added.Single();
        Assert.Equal("Order notes", invoice.Notes);
        Assert.Equal(70m, invoice.TotalNet);
        Assert.Equal(2, _invoices.InvoiceItems.Added.Count);
        Assert.Equal(-30m, _invoices.InvoiceItems.Added[1].UnitPrice);
    }

    [Fact]
    public async Task Invoice_UnknownOrder_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _invoices.OrderInvoicer.InvoiceAsync(Guid.NewGuid(), CancellationToken.None));

    [Theory]
    [InlineData(SalesOrderStatus.Cancelled)]
    [InlineData(SalesOrderStatus.Rejected)]
    public async Task Invoice_ACancelledOrRejectedOrderIsRejected(string status)
    {
        var order = Sales.AddOrder(status: status);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.OrderInvoicer.InvoiceAsync(order.Id, CancellationToken.None));

        Assert.Contains("A cancelled order cannot be invoiced.", error.Errors[SalesOrderInvoicer.OrderField]);
    }

    [Fact]
    public async Task Invoice_AnOrderAlreadyBilledIsRejected()
    {
        var order = Sales.AddOrder();
        var line = Sales.AddItem(order, "A", 0, quantity: 1m, invoiced: 1m);
        order.RecordBilling([line]);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.OrderInvoicer.InvoiceAsync(order.Id, CancellationToken.None));

        Assert.Contains("This order has already been invoiced.", error.Errors[SalesOrderInvoicer.OrderField]);
    }

    [Fact]
    public async Task Invoice_WithoutOpenLinesHasNothingToInvoice()
    {
        var order = Sales.AddOrder();
        _ = Sales.AddItem(order, "A", 0, quantity: 1m, invoiced: 1m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.OrderInvoicer.InvoiceAsync(order.Id, CancellationToken.None));

        Assert.Contains("Nothing left to invoice.", error.Errors[SalesOrderInvoicer.OrderField]);
    }

    [Fact]
    public async Task Deposit_SplitsThePercentageOverTheTaxRatesOfTheOrder()
    {
        var order = Sales.AddOrder();
        _ = Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 100m, taxRate: 22m);
        _ = Sales.AddItem(order, "B", 1, quantity: 1m, unitPrice: 50m, taxRate: 8.1m);
        _ = Sales.AddItem(order, "C", 2, quantity: 1m, unitPrice: 50m, taxRate: 22m);
        _ = Sales.AddItem(order, "Free", 3, quantity: 1m, unitPrice: 0m, taxRate: 0m);

        var dto = await _invoices.OrderInvoicer.DepositAsync(order.Id, 30m, CancellationToken.None);

        var invoice = Assert.Single(_invoices.Invoices.Added);
        Assert.Equal(dto.Id, invoice.Id);
        Assert.True(invoice.IsDeposit);
        Assert.Equal(60m, invoice.TotalNet);
        var lines = _invoices.InvoiceItems.Added;
        Assert.Equal([45m, 15m], lines.Select(l => l.UnitPrice));
        Assert.Equal([22m, 8.1m], lines.Select(l => l.TaxRate));
        Assert.Equal($"Deposit for order {order.OrderNumber} (30%)", lines[0].Description);
        Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Invoice, invoice.Id, "deposit_invoiced_from_order", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Deposit_DropsAShareThatRoundsToZero()
    {
        var order = Sales.AddOrder();
        _ = Sales.AddItem(order, "Big", 0, quantity: 1m, unitPrice: 1000m, taxRate: 22m);
        _ = Sales.AddItem(order, "Tiny", 1, quantity: 1m, unitPrice: 0.01m, taxRate: 8.1m);

        _ = await _invoices.OrderInvoicer.DepositAsync(order.Id, 0.01m, CancellationToken.None);

        var line = Assert.Single(_invoices.InvoiceItems.Added);
        Assert.Equal((0.1m, 22m), (line.UnitPrice, line.TaxRate));
    }

    [Fact]
    public async Task Deposit_BeyondTheOrderTotalIsRejected()
    {
        var order = Sales.AddOrder();
        _ = Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 100m);
        var earlier = _invoices.AddInvoice("INV-D", gross: 160m, tax: 0m);
        earlier.MarkDeposit();
        earlier.SetSources(null, order.Id, null, null, null);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.OrderInvoicer.DepositAsync(order.Id, 50m, CancellationToken.None));

        Assert.Contains("percentage", error.Errors.Keys);
    }

    [Fact]
    public async Task Deposit_ThatRoundsToNothingIsRejected()
    {
        var order = Sales.AddOrder();
        _ = Sales.AddItem(order, "A", 0, quantity: 1m, unitPrice: 1m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.OrderInvoicer.DepositAsync(order.Id, 0.1m, CancellationToken.None));

        Assert.Contains("percentage", error.Errors.Keys);
    }

    [Fact]
    public async Task Deposit_OfAnOrderWithoutValueHasNothingLeftToInvoice()
    {
        var order = Sales.AddOrder();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.OrderInvoicer.DepositAsync(order.Id, 10m, CancellationToken.None));

        Assert.Contains(SalesOrderInvoicer.OrderField, error.Errors.Keys);
    }
}
