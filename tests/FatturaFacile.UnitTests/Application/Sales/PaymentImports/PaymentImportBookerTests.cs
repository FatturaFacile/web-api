// <copyright file="PaymentImportBookerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.PaymentImports;

public sealed class PaymentImportBookerTests
{
    private readonly PaymentImportsHarness _harness = new();

    [Fact]
    public async Task Record_AddsAPaymentAndUpdatesTheInvoice()
    {
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);
        var line = PaymentImportsHarness.NewLine(100m, booked: new DateOnly(2026, 6, 10), reference: "REF");

        var payment = await _harness.Booker.RecordAsync(invoice, line, "ENTRY", CancellationToken.None);

        Assert.Equal((100m, new DateOnly(2026, 6, 10), "REF", InvoicePayment.TypePayment), (payment.Amount, payment.PaidAt, payment.Reference, payment.Type));
        Assert.Equal((100m, InvoiceStatuses.PartiallyPaid), (invoice.TotalPaid, invoice.PaymentStatus));
        Assert.Contains(payment, _harness.Invoices.Payments.Added);
        _harness.Invoices.Sales.Events.Verify(
            e => e.RecordAsync(DocumentTypes.Invoice, invoice.Id, "payment_recorded", It.IsAny<IReadOnlyDictionary<string, object?>>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Record_UsesTodayAndTheBankReferenceWhenTheCreditHasNone()
    {
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);

        var payment = await _harness.Booker.RecordAsync(invoice, PaymentImportsHarness.NewLine(10m), new string('r', 150), CancellationToken.None);

        Assert.Equal((SalesFixtures.Today, 100), (payment.PaidAt, payment.Reference!.Length));
    }

    [Fact]
    public async Task Record_RefusesAProformaAndAnExcessPayment()
    {
        var proforma = _harness.Invoices.AddInvoice("PRO-1", InvoiceTypes.Proforma);
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);

        var onProforma = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Booker.RecordAsync(proforma, PaymentImportsHarness.NewLine(), null, CancellationToken.None));
        var excess = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Booker.RecordAsync(invoice, PaymentImportsHarness.NewLine(500m), null, CancellationToken.None));

        Assert.Contains("invoice", onProforma.Errors.Keys);
        Assert.Contains("amount", excess.Errors.Keys);
    }

    [Fact]
    public async Task Record_RequiresItsArguments()
    {
        var invoice = _harness.Invoices.AddInvoice();

        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Booker.RecordAsync(null!, PaymentImportsHarness.NewLine(), null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Booker.RecordAsync(invoice, null!, null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Booker.BookAsync(null!, PaymentImportsHarness.NewLine(), null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Booker.BookAsync(invoice, null!, null, CancellationToken.None));
    }

    [Fact]
    public async Task Book_MatchesTheLineAndPaysTheInvoice()
    {
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);
        var line = PaymentImportsHarness.NewLine(122m);

        var booked = await _harness.Booker.BookAsync(invoice, line, "ENTRY", CancellationToken.None);

        Assert.True(booked);
        Assert.True(line.IsMatched);
        Assert.Equal(invoice.Id, line.InvoiceId);
        Assert.Equal(InvoiceStatuses.Paid, invoice.PaymentStatus);
    }

    [Fact]
    public async Task Book_RecordsTheFeeTheBankKeptAsASeparateBankFeePayment()
    {
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);
        var line = PaymentImportsHarness.NewLine(120m, fee: 5m);

        Assert.True(await _harness.Booker.BookAsync(invoice, line, null, CancellationToken.None));

        Assert.Equal([InvoicePayment.TypePayment, InvoicePayment.TypeBankFee], _harness.Invoices.Payments.Added.Select(p => p.Type));
        Assert.Equal(2m, _harness.Invoices.Payments.Added[1].Amount);
        Assert.Equal(InvoiceStatuses.Paid, invoice.PaymentStatus);
    }

    [Fact]
    public async Task Book_SkipsTheFeeWhenNothingIsLeftToPay()
    {
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);

        Assert.True(await _harness.Booker.BookAsync(invoice, PaymentImportsHarness.NewLine(122m, fee: 5m), null, CancellationToken.None));

        Assert.Single(_harness.Invoices.Payments.Added);
    }

    [Fact]
    public async Task Book_LeavesACreditInAnotherCurrencyUnmatchedWithANote()
    {
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);
        var line = PaymentImportsHarness.NewLine(122m, currency: "CHF");

        Assert.False(await _harness.Booker.BookAsync(invoice, line, null, CancellationToken.None));

        Assert.False(line.IsMatched);
        Assert.Contains("Currency mismatch", line.Note, StringComparison.Ordinal);
        Assert.Empty(_harness.Invoices.Payments.Added);
    }

    [Fact]
    public async Task Book_LeavesACreditThatCannotBeRecordedUnmatchedWithANote()
    {
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);
        var line = PaymentImportsHarness.NewLine(500m);

        Assert.False(await _harness.Booker.BookAsync(invoice, line, null, CancellationToken.None));

        Assert.False(line.IsMatched);
        Assert.Contains("Payment exceeds the outstanding balance.", line.Note, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Book_PostsTheReceiptToTheDefaultBankLedgerAccount()
    {
        var bank = Guid.NewGuid();
        var entry = Guid.NewGuid();
        _harness.BankAccounts.Setup(b => b.DefaultLedgerAccountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(bank);
        _harness.Invoices.PaymentJournal
            .Setup(j => j.PostAsync(It.IsAny<Invoice>(), It.IsAny<InvoicePayment>(), bank, It.IsAny<CancellationToken>()))
            .ReturnsAsync(entry);
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);

        Assert.True(await _harness.Booker.BookAsync(invoice, PaymentImportsHarness.NewLine(122m), null, CancellationToken.None));

        var payment = Assert.Single(_harness.Invoices.Payments.Added);
        Assert.Equal((bank, entry), (payment.BankAccountId, payment.JournalEntryId));
    }

    [Fact]
    public async Task Record_PostsAManualReceiptToTheDefaultBankLedgerAccount()
    {
        var bank = Guid.NewGuid();
        _harness.BankAccounts.Setup(b => b.DefaultLedgerAccountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(bank);
        var invoice = _harness.Invoices.AddInvoice(gross: 122m);

        var payment = await _harness.Booker.RecordAsync(invoice, PaymentImportsHarness.NewLine(50m), null, CancellationToken.None);

        Assert.Equal(bank, payment.BankAccountId);
        _harness.Invoices.PaymentJournal.Verify(j => j.PostAsync(invoice, payment, bank, It.IsAny<CancellationToken>()), Times.Once);
    }
}
