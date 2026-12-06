// <copyright file="DeferredInvoicerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class DeferredInvoicerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Issue_CollectsSeveralNotesOfACustomerInOneInvoice()
    {
        var contact = Guid.NewGuid();
        var first = _invoices.AddIssuedNote(contact, number: "DDT-2026-0001");
        var second = _invoices.AddIssuedNote(contact, number: "DDT-2026-0002");

        var dto = await _invoices.Deferred.IssueAsync([first.Id, second.Id], BillingOverrides.None, CancellationToken.None);

        Assert.Equal((contact, 20m, InvoiceStatuses.Posted), (dto.ContactId, dto.TotalNet, dto.Status));
        Assert.Equal(2, _invoices.InvoiceItems.Added.Count);
        Assert.StartsWith("Deferred invoice of delivery notes ", dto.Notes, StringComparison.Ordinal);
        Assert.Contains("DDT-2026-0001", dto.Notes, StringComparison.Ordinal);
        Assert.Contains("DDT-2026-0002", dto.Notes, StringComparison.Ordinal);
        Assert.Equal((DeliveryNoteStatus.Invoiced, DeliveryNoteStatus.Invoiced), (first.Status, second.Status));
        Assert.Null(dto.DeliveryNoteId);
        Assert.Null(dto.SalesOrderId);
        Assert.Equal(("MP05", "TP02"), (dto.PaymentMethod, dto.PaymentTerms));
        _invoices.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Invoice, dto.Id, "invoiced_from_delivery_notes", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Issue_ASingleNoteLinksTheInvoiceToTheNoteAndItsOrder()
    {
        var order = _invoices.Delivery.ConfirmedOrderWithLines(5m);
        var orderLine = _invoices.Sales.Items.Items.Single();
        var note = _invoices.Delivery.AddNote(status: DeliveryNoteStatus.Issued, contact: order.ContactId, order: order.Id);
        _ = _invoices.Delivery.AddNoteItem(note, "Shipped", 0, quantity: 5m, unitPrice: 10m, taxRate: 22m, orderItem: orderLine.Id);

        var dto = await _invoices.Deferred.IssueAsync([note.Id], BillingOverrides.None, CancellationToken.None);

        Assert.Equal((note.Id, order.Id), (dto.DeliveryNoteId, dto.SalesOrderId));
        Assert.Equal(5m, orderLine.QuantityInvoiced);
        Assert.Equal(SalesOrder.BillingBilled, order.BillingStatus);
        Assert.Equal(DeliveryNoteStatus.Invoiced, note.Status);
    }

    [Fact]
    public async Task Issue_SeveralNotesOfTheSameOrderLinkTheOrderButNotTheNote()
    {
        var order = _invoices.Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        var first = _invoices.AddIssuedNote(order.ContactId, order.Id, "DDT-2026-0001");
        var second = _invoices.AddIssuedNote(order.ContactId, order.Id, "DDT-2026-0002");

        var dto = await _invoices.Deferred.IssueAsync([first.Id, second.Id], BillingOverrides.None, CancellationToken.None);

        Assert.Equal(order.Id, dto.SalesOrderId);
        Assert.Null(dto.DeliveryNoteId);
    }

    [Fact]
    public async Task Issue_NotesOfDifferentOrdersLinkNeitherOrder()
    {
        var contact = Guid.NewGuid();
        var firstOrder = _invoices.Sales.AddOrder("SO-2026-0001", SalesOrderStatus.Confirmed, contact);
        var secondOrder = _invoices.Sales.AddOrder("SO-2026-0002", SalesOrderStatus.Confirmed, contact);
        var first = _invoices.AddIssuedNote(contact, firstOrder.Id, "DDT-2026-0001");
        var second = _invoices.AddIssuedNote(contact, secondOrder.Id, "DDT-2026-0002");

        var dto = await _invoices.Deferred.IssueAsync([first.Id, second.Id], BillingOverrides.None, CancellationToken.None);

        Assert.Null(dto.SalesOrderId);
    }

    [Fact]
    public async Task Issue_RepeatedIdsCountOnce()
    {
        var note = _invoices.AddIssuedNote(Guid.NewGuid());

        var dto = await _invoices.Deferred.IssueAsync([note.Id, note.Id], BillingOverrides.None, CancellationToken.None);

        Assert.Equal((note.Id, 10m), (dto.DeliveryNoteId, dto.TotalNet));
    }

    [Fact]
    public async Task Issue_TakesTheHeaderStatedByTheCaller()
    {
        var note = _invoices.AddIssuedNote(Guid.NewGuid());
        var overrides = new BillingOverrides
        {
            Date = new Optional<DateOnly?>(new DateOnly(2026, 7, 1)),
            DueDate = new Optional<DateOnly?>(new DateOnly(2026, 8, 31)),
            Notes = new Optional<string?>("Custom"),
        };

        var dto = await _invoices.Deferred.IssueAsync([note.Id], overrides, CancellationToken.None);

        Assert.Equal((new DateOnly(2026, 7, 1), new DateOnly(2026, 8, 31), "Custom"), (dto.Date, dto.DueDate, dto.Notes));
    }

    [Fact]
    public async Task Issue_AnOrderInAForeignCurrencyIsInvoicedAtTheFrozenRate()
    {
        var order = _invoices.Sales.AddOrder(status: SalesOrderStatus.Confirmed, currency: "CHF");
        var note = _invoices.AddIssuedNote(order.ContactId, order.Id);
        _ = _invoices.AddRate("CHF", "EUR", SalesFixtures.Today, 1.05m);

        var dto = await _invoices.Deferred.IssueAsync([note.Id], BillingOverrides.None, CancellationToken.None);

        Assert.Equal(("CHF", 1.05m), (dto.Currency, dto.ExchangeRate));
    }

    [Fact]
    public async Task Issue_WithoutTheRateNothingIsInvoiced()
    {
        var order = _invoices.Sales.AddOrder(status: SalesOrderStatus.Confirmed, currency: "CHF");
        var note = _invoices.AddIssuedNote(order.ContactId, order.Id);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.Deferred.IssueAsync([note.Id], BillingOverrides.None, CancellationToken.None));

        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
        Assert.Equal(DeliveryNoteStatus.Issued, note.Status);
        Assert.Empty(_invoices.Invoices.Added);
    }

    [Fact]
    public async Task Issue_AnUnknownNoteIsRefused()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Deferred.IssueAsync([Guid.NewGuid()], BillingOverrides.None, CancellationToken.None));

        Assert.Equal(["One or more delivery notes were not found."], error.Errors[DeferredInvoicer.NotesField]);
    }

    [Fact]
    public async Task Issue_OneUnknownNoteAmongKnownOnesRefusesTheWhole()
    {
        var note = _invoices.AddIssuedNote(Guid.NewGuid());

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Deferred.IssueAsync([note.Id, Guid.NewGuid()], BillingOverrides.None, CancellationToken.None));

        Assert.Contains(DeferredInvoicer.NotesField, error.Errors.Keys);
        Assert.Equal(DeliveryNoteStatus.Issued, note.Status);
    }

    [Fact]
    public async Task Issue_NotesOfDifferentCustomersAreRefused()
    {
        var first = _invoices.AddIssuedNote(Guid.NewGuid(), number: "DDT-2026-0001");
        var second = _invoices.AddIssuedNote(Guid.NewGuid(), number: "DDT-2026-0002");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Deferred.IssueAsync([first.Id, second.Id], BillingOverrides.None, CancellationToken.None));

        Assert.Equal(["A deferred invoice collects delivery notes of a single customer."], error.Errors[DeferredInvoicer.NotesField]);
    }

    [Fact]
    public async Task Issue_ANoteThatWasNotDispatchedIsRefused()
    {
        var note = _invoices.Delivery.AddNote("DDT-2026-0009", DeliveryNoteStatus.Draft, Guid.NewGuid());
        _ = _invoices.Delivery.AddNoteItem(note);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Deferred.IssueAsync([note.Id], BillingOverrides.None, CancellationToken.None));

        Assert.Equal(["Delivery note DDT-2026-0009 has not been dispatched."], error.Errors[DeferredInvoicer.NotesField]);
    }

    [Fact]
    public async Task Issue_ANoteAlreadyInvoicedIsRefused()
    {
        var note = _invoices.AddIssuedNote(Guid.NewGuid());
        var earlier = _invoices.AddInvoice();
        earlier.SetSources(null, null, note.Id, null, null);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Deferred.IssueAsync([note.Id], BillingOverrides.None, CancellationToken.None));

        Assert.Equal(["This delivery note has already been invoiced."], error.Errors[DeferredInvoicer.NotesField]);
    }

    [Fact]
    public async Task Issue_NotesWithoutLinesHaveNothingToInvoice()
    {
        var note = _invoices.Delivery.AddNote("DDT-2026-0009", DeliveryNoteStatus.Issued, Guid.NewGuid());

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Deferred.IssueAsync([note.Id], BillingOverrides.None, CancellationToken.None));

        Assert.Equal(["Nothing left to invoice."], error.Errors[DeferredInvoicer.NotesField]);
    }

    [Fact]
    public async Task Issue_OrdersInDifferentCurrenciesAreRefused()
    {
        var contact = Guid.NewGuid();
        var euro = _invoices.Sales.AddOrder("SO-2026-0001", SalesOrderStatus.Confirmed, contact);
        var franc = _invoices.Sales.AddOrder("SO-2026-0002", SalesOrderStatus.Confirmed, contact, currency: "CHF");
        var first = _invoices.AddIssuedNote(contact, euro.Id, "DDT-2026-0001");
        var second = _invoices.AddIssuedNote(contact, franc.Id, "DDT-2026-0002");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Deferred.IssueAsync([first.Id, second.Id], BillingOverrides.None, CancellationToken.None));

        Assert.Equal(["A deferred invoice collects delivery notes of orders in a single currency."], error.Errors[DeferredInvoicer.NotesField]);
    }

    [Fact]
    public async Task Issue_NullArguments_Throw()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Deferred.IssueAsync(null!, BillingOverrides.None, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Deferred.IssueAsync([], null!, CancellationToken.None));
    }
}
