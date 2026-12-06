// <copyright file="DeliveryNoteInvoicerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class DeliveryNoteInvoicerTests
{
    private readonly InvoiceHarness _invoices = new();

    private DeliveryNoteHarness Delivery => _invoices.Delivery;

    [Fact]
    public async Task Invoice_ANoteOfAnOrderBillsItsLinesAndRecordsThemOnTheOrder()
    {
        var order = Delivery.ConfirmedOrderWithLines(5m);
        var orderLine = _invoices.Sales.Items.Items.Single();
        var note = Delivery.AddNote(status: DeliveryNoteStatus.Issued, order: order.Id);
        _ = Delivery.AddNoteItem(note, "Shipped", 0, quantity: 5m, unitPrice: 10m, taxRate: 22m, orderItem: orderLine.Id);

        var dto = await _invoices.NoteInvoicer.InvoiceAsync(note.Id, CancellationToken.None);

        var invoice = Assert.Single(_invoices.Invoices.Added);
        Assert.Equal(dto.Id, invoice.Id);
        Assert.Equal((order.Id, note.Id), (invoice.SalesOrderId, invoice.DeliveryNoteId));
        Assert.Equal("Generated from Delivery Note " + note.DdtNumber, invoice.Notes);
        Assert.Equal(SalesOrderInvoicer.DefaultPaymentMethod, invoice.PaymentMethod);
        Assert.Equal(DeliveryNoteStatus.Invoiced, note.Status);
        Assert.Equal(5m, orderLine.QuantityInvoiced);
        Assert.Equal(SalesOrder.BillingBilled, order.BillingStatus);
        Assert.Equal(SalesFixtures.Today.AddDays(30), invoice.DueDate);
        _invoices.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Invoice, invoice.Id, "invoiced_from_delivery_note", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Invoice_ANoteWithoutOrderKeepsItsOwnNotes()
    {
        var note = Delivery.AddNote();
        note.SetNotes("Fragile");
        _ = Delivery.AddNoteItem(note);

        _ = await _invoices.NoteInvoicer.InvoiceAsync(note.Id, CancellationToken.None);

        var invoice = Assert.Single(_invoices.Invoices.Added);
        Assert.Equal("Fragile", invoice.Notes);
        Assert.Null(invoice.SalesOrderId);
        Assert.Equal("EUR", invoice.Currency);
    }

    [Fact]
    public async Task Invoice_UnknownNote_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _invoices.NoteInvoicer.InvoiceAsync(Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public async Task Invoice_AnInvoicedNoteIsRejected()
    {
        var note = Delivery.AddNote(status: DeliveryNoteStatus.Invoiced);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.NoteInvoicer.InvoiceAsync(note.Id, CancellationToken.None));

        Assert.Contains(DeliveryNoteInvoicer.NoteField, error.Errors.Keys);
    }

    [Fact]
    public async Task Invoice_ANoteAlreadyBilledByAnInvoiceIsRejected()
    {
        var note = Delivery.AddNote();
        _ = Delivery.AddNoteItem(note);
        _invoices.AddInvoice().SetSources(null, null, note.Id, null, null);

        await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.NoteInvoicer.InvoiceAsync(note.Id, CancellationToken.None));
    }

    [Fact]
    public async Task Invoice_ANoteWithoutLinesHasNothingToInvoice()
    {
        var note = Delivery.AddNote();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.NoteInvoicer.InvoiceAsync(note.Id, CancellationToken.None));

        Assert.Contains("Nothing left to invoice.", error.Errors[DeliveryNoteInvoicer.NoteField]);
    }
}
