// <copyright file="BankLinePaymentBookerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class BankLinePaymentBookerTests
{
    private readonly BankingHarness _harness = new();

    [Fact]
    public async Task BookInvoice_RecordsAPaymentLinkedToTheLineAndPostsTheReceipt()
    {
        var invoice = _harness.AddInvoice(gross: 60m);
        var line = _harness.AddLine(_harness.AddStatement(), reference: "REF");

        var paid = await _harness.Booker.BookInvoiceAsync(line, invoice, BankingVocabulary.DifferenceNone, _harness.Bank.Id, CancellationToken.None);

        var payment = Assert.Single(_harness.InvoicePayments.Items);
        Assert.Equal(60m, paid);
        Assert.Equal((line.Id, _harness.Bank.Id, "REF"), (payment.BankStatementLineId, payment.BankAccountId, payment.Reference));
        Assert.NotNull(payment.JournalEntryId);
        Assert.Equal((60m, InvoiceStatuses.Paid), (invoice.TotalPaid, invoice.PaymentStatus));
        Assert.Equal(60m, _harness.Posting.NetDebit(_harness.Bank));
        _harness.Events.Verify(
            e => e.RecordAsync(DocumentTypes.Invoice, invoice.Id, "payment_recorded", It.IsAny<IReadOnlyDictionary<string, object?>>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task BookInvoice_PostsToTheStandardBankAccountWhenTheLedgerAccountIsUnknown()
    {
        var invoice = _harness.AddInvoice();
        var line = _harness.AddLine(_harness.AddStatement());

        _ = await _harness.Booker.BookInvoiceAsync(line, invoice, BankingVocabulary.DifferenceNone, bankLedgerAccountId: null, CancellationToken.None);

        Assert.NotNull(Assert.Single(_harness.InvoicePayments.Items).JournalEntryId);
        Assert.Equal(60m, _harness.Posting.NetDebit(_harness.Posting.Account("1020")));
    }

    [Fact]
    public async Task BookInvoice_PostsNothingWhileTheInvoiceIsNotInTheLedger()
    {
        var invoice = _harness.AddInvoice();
        invoice.LinkJournalEntry(null);
        var line = _harness.AddLine(_harness.AddStatement());

        _ = await _harness.Booker.BookInvoiceAsync(line, invoice, BankingVocabulary.DifferenceNone, _harness.Bank.Id, CancellationToken.None);

        Assert.Null(Assert.Single(_harness.InvoicePayments.Items).JournalEntryId);
        Assert.Empty(_harness.Posting.Journals.Entries.Items);
    }

    [Fact]
    public async Task BookInvoice_PartialHandlingPaysWhatTheLineBrings()
    {
        var invoice = _harness.AddInvoice(gross: 100m);
        var line = _harness.AddLine(_harness.AddStatement(), amount: 40m, description: new string('d', 10));

        var paid = await _harness.Booker.BookInvoiceAsync(line, invoice, BankingVocabulary.DifferencePartial, null, CancellationToken.None);

        Assert.Equal(40m, paid);
        Assert.Equal((40m, InvoiceStatuses.PartiallyPaid), (invoice.TotalPaid, invoice.PaymentStatus));
    }

    [Fact]
    public async Task BookInvoice_WriteOffClosesTheRestAsABankFee()
    {
        var invoice = _harness.AddInvoice(gross: 100m);
        var line = _harness.AddLine(_harness.AddStatement(), amount: 90m);

        var paid = await _harness.Booker.BookInvoiceAsync(line, invoice, BankingVocabulary.DifferenceWriteOff, null, CancellationToken.None);

        Assert.Equal(90m, paid);
        Assert.Equal(2, _harness.InvoicePayments.Items.Count);
        Assert.Contains(_harness.InvoicePayments.Items, p => string.Equals(p.Type, InvoicePayment.TypeBankFee, StringComparison.Ordinal) && p.Amount == 10m);
        Assert.Equal(InvoiceStatuses.Paid, invoice.PaymentStatus);
    }

    [Fact]
    public async Task BookInvoice_CapsAWriteOffPaymentAtTheOpenAmount()
    {
        var invoice = _harness.AddInvoice(gross: 50m);
        var line = _harness.AddLine(_harness.AddStatement(), amount: 80m);

        var paid = await _harness.Booker.BookInvoiceAsync(line, invoice, BankingVocabulary.DifferenceWriteOff, null, CancellationToken.None);

        Assert.Equal(50m, paid);
        _ = Assert.Single(_harness.InvoicePayments.Items);
    }

    [Fact]
    public async Task BookInvoice_RefusesProformaCreditNoteCurrencyExcessAndSettledInvoices()
    {
        var statement = _harness.AddStatement();
        var line = _harness.AddLine(statement, amount: 80m);
        var proforma = _harness.AddInvoice("P-1", type: InvoiceTypes.Proforma);
        var credit = _harness.AddInvoice("C-1", type: InvoiceTypes.CreditNote);
        var chf = _harness.AddInvoice("I-2", currency: "CHF");
        var small = _harness.AddInvoice("I-3", gross: 10m);
        var settled = _harness.AddInvoice("I-4", gross: 10m);
        settled.ApplyCollected(10m);

        foreach (var (invoice, handling, field) in new[]
        {
            (proforma, "none", "invoice_id"),
            (credit, "none", "invoice_id"),
            (chf, "none", "invoice_id"),
            (small, "none", "amount"),
            (settled, "partial", "invoice_id"),
        })
        {
            var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Booker.BookInvoiceAsync(line, invoice, handling, null, CancellationToken.None));
            Assert.Contains(field, error.Errors.Keys);
        }

        Assert.Empty(_harness.InvoicePayments.Items);
    }

    [Fact]
    public async Task BookInvoice_ChecksItsArguments()
    {
        var invoice = _harness.AddInvoice();
        var line = _harness.AddLine(_harness.AddStatement());

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Booker.BookInvoiceAsync(null!, invoice, "none", null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Booker.BookInvoiceAsync(line, null!, "none", null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Booker.BookInvoiceAsync(line, invoice, null!, null, CancellationToken.None));
    }

    [Fact]
    public async Task BookPassiveInvoice_RecordsAPaymentLinkedToTheLineAndPostsIt()
    {
        var invoice = _harness.AddPassive(total: 122m);
        var line = _harness.AddLine(_harness.AddStatement(), BankingVocabulary.Debit, 122m, "F-77", reference: "E2E");

        var paid = await _harness.Booker.BookPassiveInvoiceAsync(line, invoice, BankingVocabulary.DifferenceNone, _harness.Bank.Id, CancellationToken.None);

        var payment = Assert.Single(_harness.SupplierPayments.Items);
        Assert.Equal(122m, paid);
        Assert.Equal((line.Id, "E2E", SupplierPayment.PaymentType), (payment.BankStatementLineId, payment.Reference, payment.Type));
        Assert.Equal(PassiveInvoiceStatuses.Paid, invoice.PaymentStatus);
        Assert.Equal(-122m, _harness.Posting.NetDebit(_harness.Bank));
    }

    [Fact]
    public async Task BookPassiveInvoice_WriteOffRecordsACashDiscountForTheRest()
    {
        var invoice = _harness.AddPassive(total: 122m);
        var line = _harness.AddLine(_harness.AddStatement(), BankingVocabulary.Debit, 100m, "F-77");

        _ = await _harness.Booker.BookPassiveInvoiceAsync(line, invoice, BankingVocabulary.DifferenceWriteOff, null, CancellationToken.None);

        Assert.Equal(2, _harness.SupplierPayments.Items.Count);
        Assert.Contains(_harness.SupplierPayments.Items, p => string.Equals(p.Type, SupplierPayment.CashDiscountType, StringComparison.Ordinal) && p.Amount == 22m && p.BankStatementLineId == line.Id);
        Assert.Equal(2, _harness.Posting.Journals.Entries.Items.Count);
        Assert.Equal(122m, _harness.Posting.NetDebit(_harness.Payables));
        Assert.Equal(-22m, _harness.Posting.NetDebit(_harness.Posting.Account("4090")));
        Assert.Equal((122m, PassiveInvoiceStatuses.Paid), (invoice.TotalPaid, invoice.PaymentStatus));
    }

    [Fact]
    public async Task BookPassiveInvoice_RefusesCurrencyExcessAndPaymentBlockedInvoices()
    {
        var statement = _harness.AddStatement();
        var line = _harness.AddLine(statement, BankingVocabulary.Debit, 500m);
        var small = _harness.AddPassive("F-1", 10m);
        var chf = _harness.AddPassive("F-2", 1000m);
        chf.SetKind(PassiveInvoiceStatuses.InvoiceDocumentType, "CHF");
        var blocked = _harness.AddPassive("F-3", 1000m);
        blocked.BlockForMatch("price_mismatch");

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Booker.BookPassiveInvoiceAsync(line, small, "none", null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Booker.BookPassiveInvoiceAsync(line, chf, "none", null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Booker.BookPassiveInvoiceAsync(line, blocked, "none", null, CancellationToken.None));
        Assert.Empty(_harness.SupplierPayments.Items);
    }

    [Fact]
    public async Task BookPassiveInvoice_ChecksItsArguments()
    {
        var invoice = _harness.AddPassive();
        var line = _harness.AddLine(_harness.AddStatement(), BankingVocabulary.Debit);

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Booker.BookPassiveInvoiceAsync(null!, invoice, "none", null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Booker.BookPassiveInvoiceAsync(line, null!, "none", null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Booker.BookPassiveInvoiceAsync(line, invoice, null!, null, CancellationToken.None));
    }

    [Fact]
    public async Task Undo_RemovesTheReceiptsReversesTheEntriesAndRestoresTheInvoice()
    {
        var invoice = _harness.AddInvoice(gross: 100m);
        var line = _harness.AddLine(_harness.AddStatement(), amount: 90m);
        _ = await _harness.Booker.BookInvoiceAsync(line, invoice, BankingVocabulary.DifferenceWriteOff, _harness.Bank.Id, CancellationToken.None);

        await _harness.Booker.UndoAsync(line, CancellationToken.None);

        Assert.Empty(_harness.InvoicePayments.Items);
        Assert.Equal(0m, invoice.TotalPaid);
        Assert.Equal(0m, _harness.Posting.NetDebit(_harness.Bank));
        Assert.Contains(_harness.Posting.Journals.Entries.Items, e => e.ReversalJournalEntryId is not null);
    }

    [Fact]
    public async Task Undo_RemovesTheSupplierPaymentsAndRecomputesThePaidTotal()
    {
        var invoice = _harness.AddPassive(total: 122m);
        var other = new SupplierPayment(invoice.Id, 22m, BankingHarness.BookingDate, SupplierPayment.PaymentType);
        _harness.SupplierPayments.Items.Add(other);
        var line = _harness.AddLine(_harness.AddStatement(), BankingVocabulary.Debit, 100m, "F-77");
        _ = await _harness.Booker.BookPassiveInvoiceAsync(line, invoice, BankingVocabulary.DifferenceNone, _harness.Bank.Id, CancellationToken.None);

        await _harness.Booker.UndoAsync(line, CancellationToken.None);

        Assert.Equal(other, Assert.Single(_harness.SupplierPayments.Items));
        Assert.Equal(22m, invoice.TotalPaid);
        Assert.Equal(0m, _harness.Posting.NetDebit(_harness.Bank));
    }

    [Fact]
    public async Task Undo_DoesNothingForALineWithoutPaymentsAndChecksItsArgument()
    {
        var line = _harness.AddLine(_harness.AddStatement());

        await _harness.Booker.UndoAsync(line, CancellationToken.None);

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Booker.UndoAsync(null!, CancellationToken.None));
        Assert.Empty(_harness.Posting.Journals.Entries.Items);
    }

    [Fact]
    public async Task Undo_IgnoresPaymentsWithoutAJournalEntryOrAnInvoice()
    {
        var line = _harness.AddLine(_harness.AddStatement());
        var stray = new InvoicePayment(Guid.NewGuid(), 5m, BankingHarness.BookingDate);
        stray.LinkStatementLine(line.Id);
        _harness.InvoicePayments.Items.Add(stray);
        var supplierStray = new SupplierPayment(Guid.NewGuid(), 5m, BankingHarness.BookingDate, SupplierPayment.PaymentType);
        supplierStray.LinkStatementLine(line.Id);
        _harness.SupplierPayments.Items.Add(supplierStray);

        await _harness.Booker.UndoAsync(line, CancellationToken.None);

        Assert.Empty(_harness.InvoicePayments.Items);
        Assert.Empty(_harness.SupplierPayments.Items);
    }

    [Fact]
    public async Task BookInvoice_TruncatesALongReferenceAndFallsBackToTheEntryReference()
    {
        var invoice = _harness.AddInvoice(gross: 100m);
        var statement = _harness.AddStatement();
        var longLine = _harness.AddLine(statement, amount: 10m, reference: new string('r', 150));
        var entryLine = _harness.AddLine(statement, amount: 10m);

        _ = await _harness.Booker.BookInvoiceAsync(longLine, invoice, "partial", null, CancellationToken.None);
        _ = await _harness.Booker.BookInvoiceAsync(entryLine, invoice, "partial", null, CancellationToken.None);

        Assert.Equal([100, 6], _harness.InvoicePayments.Items.Select(p => p.Reference!.Length));
    }
}
