// <copyright file="DeliveryNoteInvoicerOverridesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class DeliveryNoteInvoicerOverridesTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Invoice_TakesTheHeaderStatedByTheCaller()
    {
        var note = _invoices.AddIssuedNote(Guid.NewGuid());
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

        var dto = await _invoices.NoteInvoicer.InvoiceAsync(note.Id, overrides, CancellationToken.None);

        Assert.Equal((new DateOnly(2026, 7, 1), new DateOnly(2026, 8, 31), "Custom"), (dto.Date, dto.DueDate, dto.Notes));
        Assert.Equal(("MP01", "TP01", "Bank", "CH9300762011623852957"), (dto.PaymentMethod, dto.PaymentTerms, dto.BankName, dto.BankIban));
        Assert.Equal(note.Id, dto.DeliveryNoteId);
    }

    [Fact]
    public async Task Invoice_AnOrderInAForeignCurrencyIsInvoicedAtTheFrozenRate()
    {
        var order = _invoices.Sales.AddOrder(status: SalesOrderStatus.Confirmed, currency: "CHF");
        var note = _invoices.AddIssuedNote(order.ContactId, order.Id);
        _ = _invoices.AddRate("CHF", "EUR", SalesFixtures.Today, 1.05m);

        var dto = await _invoices.NoteInvoicer.InvoiceAsync(note.Id, CancellationToken.None);

        Assert.Equal(("CHF", 1.05m), (dto.Currency, dto.ExchangeRate));
    }

    [Fact]
    public async Task Invoice_WithoutTheRateTheNoteIsLeftUntouched()
    {
        var order = _invoices.Sales.AddOrder(status: SalesOrderStatus.Confirmed, currency: "CHF");
        var note = _invoices.AddIssuedNote(order.ContactId, order.Id);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.NoteInvoicer.InvoiceAsync(note.Id, CancellationToken.None));

        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
        Assert.Equal(DeliveryNoteStatus.Issued, note.Status);
        Assert.Empty(_invoices.Invoices.Added);
    }
}
