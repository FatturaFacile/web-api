// <copyright file="InvoiceEmissionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceEmissionTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Emit_FreezesTheRateConsumesTheDeclarationSchedulesTheInstallmentsAndPostsTheInvoice()
    {
        var term = _invoices.AddPaymentTerm(30, endOfMonth: false, (50m, 10), (50m, 20));
        var invoice = Draft(net: 400m);
        invoice.SetPaymentDetails(term.Id, null, null);
        var declaration = _invoices.AddDeclaration(invoice.ContactId);
        invoice.LinkDeclaration(declaration.Id);

        await _invoices.Emission.EmitAsync(invoice, [], CancellationToken.None);

        Assert.Equal((1m, InvoiceExchangeRateSources.AccountingCurrency), (invoice.ExchangeRate, invoice.ExchangeRateSource));
        Assert.Equal(400m, declaration.ConsumedAmount);
        Assert.Equal([200m, 200m], _invoices.InvoiceInstallments.Added.Select(r => r.Amount));
        Assert.Equal((InvoiceStatuses.Posted, DeliveryNoteHarness.LocalNow, _invoices.UserId), (invoice.Status, invoice.PostedAt, invoice.PostedBy));
    }

    [Fact]
    public async Task Emit_ACreditNoteDoesNotTouchTheDeclaration()
    {
        var creditNote = Draft(net: 400m, type: InvoiceTypes.CreditNote);
        var declaration = _invoices.AddDeclaration(Guid.NewGuid());
        creditNote.LinkDeclaration(declaration.Id);

        await _invoices.Emission.EmitAsync(creditNote, [], CancellationToken.None);

        Assert.Equal(0m, declaration.ConsumedAmount);
        Assert.Equal(InvoiceStatuses.Posted, creditNote.Status);
    }

    [Fact]
    public async Task Emit_WithoutTheRateTheInvoiceStaysADraft()
    {
        var invoice = Draft(net: 100m, currency: "CHF");

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.Emission.EmitAsync(invoice, [], CancellationToken.None));

        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
        Assert.Equal(InvoiceStatuses.Draft, invoice.Status);
    }

    [Fact]
    public async Task Emit_ARefusedDeclarationLeavesTheInvoiceADraft()
    {
        var invoice = Draft(net: 100m);
        invoice.LinkDeclaration(Guid.NewGuid());

        await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Emission.EmitAsync(invoice, [], CancellationToken.None));

        Assert.Equal(InvoiceStatuses.Draft, invoice.Status);
        Assert.Empty(_invoices.InvoiceInstallments.Added);
    }

    [Fact]
    public async Task Emit_NullInvoice_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Emission.EmitAsync(null!, [], CancellationToken.None));

    [Fact]
    public async Task EnsureRate_AcceptsAKnownRate()
    {
        _ = _invoices.AddRate("CHF", "EUR", SalesFixtures.Today, 1.05m);

        var exception = await Record.ExceptionAsync(async () =>
        {
            await _invoices.Emission.EnsureRateAsync("CHF", SalesFixtures.Today, CancellationToken.None);
            await _invoices.Emission.EnsureRateAsync("EUR", SalesFixtures.Today, CancellationToken.None);
        });

        Assert.Null(exception);
    }

    [Fact]
    public async Task EnsureRate_RefusesAMissingRate()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.Emission.EnsureRateAsync("CHF", SalesFixtures.Today, CancellationToken.None));

        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
    }

    [Fact]
    public async Task EnsureRate_NullCurrency_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Emission.EnsureRateAsync(null!, SalesFixtures.Today, CancellationToken.None));

    [Fact]
    public async Task Emit_BooksTheInvoiceInTheLedgerAndKeepsTheEntry()
    {
        var invoice = Draft(net: 400m);
        var entry = Guid.NewGuid();
        _invoices.Journal.Setup(j => j.PostAsync(invoice, It.IsAny<IReadOnlyList<InvoiceItem>>(), It.IsAny<CancellationToken>())).ReturnsAsync(entry);

        await _invoices.Emission.EmitAsync(invoice, [], CancellationToken.None);

        Assert.Equal((InvoiceStatuses.Posted, entry), (invoice.Status, invoice.JournalEntryId));
    }

    [Fact]
    public async Task Emit_ARefusedLedgerPostingLeavesTheInvoiceADraft()
    {
        var invoice = Draft(net: 100m);
        _invoices.Journal.Setup(j => j.PostAsync(invoice, It.IsAny<IReadOnlyList<InvoiceItem>>(), It.IsAny<CancellationToken>())).ThrowsAsync(new RequestValidationException("Period closed."));

        await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.Emission.EmitAsync(invoice, [], CancellationToken.None));

        Assert.Equal((InvoiceStatuses.Draft, null), (invoice.Status, invoice.PostedAt));
        Assert.Null(invoice.JournalEntryId);
    }

    private static Invoice Draft(decimal net, string type = InvoiceTypes.Standard, string currency = "EUR")
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-1", type, SalesFixtures.Today, currency);
        invoice.SetTotals(net, 0m, net, 0m, net);
        return invoice;
    }
}
