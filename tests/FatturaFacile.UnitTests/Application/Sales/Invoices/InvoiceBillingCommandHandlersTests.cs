// <copyright file="InvoiceBillingCommandHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceBillingCommandHandlersTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task InvoiceSalesOrder_DelegatesToTheOrderInvoicer()
    {
        var order = _invoices.Sales.AddOrder();
        _ = _invoices.Sales.AddItem(order);

        var dto = await new InvoiceSalesOrderCommandHandler(_invoices.OrderInvoicer).Handle(new InvoiceSalesOrderCommand(order.Id), CancellationToken.None);

        Assert.Equal(order.Id, dto.SalesOrderId);
    }

    [Fact]
    public async Task Deposit_DelegatesThePercentageToTheOrderInvoicer()
    {
        var order = _invoices.Sales.AddOrder();
        _ = _invoices.Sales.AddItem(order, unitPrice: 100m);

        var dto = await new DepositInvoiceCommandHandler(_invoices.OrderInvoicer).Handle(
            new DepositInvoiceCommand(order.Id) { Percentage = new Optional<decimal?>(10m) },
            CancellationToken.None);

        Assert.True(dto.IsDeposit);
        Assert.Equal(10m, dto.TotalNet);
    }

    [Fact]
    public async Task InvoiceDeliveryNote_DelegatesToTheNoteInvoicer()
    {
        var note = _invoices.Delivery.AddNote();
        _ = _invoices.Delivery.AddNoteItem(note);

        var dto = await new InvoiceDeliveryNoteCommandHandler(_invoices.NoteInvoicer).Handle(new InvoiceDeliveryNoteCommand(note.Id), CancellationToken.None);

        Assert.Equal(note.Id, dto.DeliveryNoteId);
    }

    [Fact]
    public async Task NullRequests_Throw()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => new InvoiceSalesOrderCommandHandler(_invoices.OrderInvoicer).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new DepositInvoiceCommandHandler(_invoices.OrderInvoicer).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new InvoiceDeliveryNoteCommandHandler(_invoices.NoteInvoicer).Handle(null!, CancellationToken.None));
    }
}
