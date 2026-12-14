// <copyright file="ReceivablesCoreLedgerSynchronizerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Core;

public sealed class ReceivablesCoreLedgerSynchronizerTests
{
    private static readonly DateOnly Day = SalesFixtures.Today;
    private readonly ReceivablesCoreScenario _scenario = new();

    private CustomerLedgerSynchronizer Synchronizer => _scenario.Harness.LedgerSynchronizer;

    private IList<CustomerLedgerEntry> Ledger => _scenario.Harness.Ledger.Items;

    [Fact]
    public async Task Sync_LinksTheLedgerEntriesOfTheInvoiceAndOfItsReceipt()
    {
        var invoice = _scenario.AddInvoice("INV-1", gross: 100m);
        var issue = Guid.NewGuid();
        invoice.LinkJournalEntry(issue);
        var payment = _scenario.AddPayment(invoice, 40m);
        var receipt = Guid.NewGuid();
        payment.LinkJournalEntry(receipt);

        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);

        Assert.Equal(new[] { issue, receipt }.Order(), Ledger.Select(e => e.GlJournalEntryId!.Value).Order());
    }

    [Fact]
    public async Task Sync_PostsAnInvoiceAsADebitWithADefaultDueDate()
    {
        var invoice = _scenario.AddInvoice("INV-1", gross: 122m);

        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);

        var entry = Assert.Single(Ledger);
        Assert.Equal((CustomerLedgerEntry.TypeInvoice, 122m, 0m, 122m, "INV-1"), (entry.EntryType, entry.DebitAmount, entry.CreditAmount, entry.BalanceAfter, entry.DocumentReference));
        Assert.Equal((invoice.Date, invoice.Date.AddDays(30), CustomerLedgerEntry.StatusOpen), (entry.EntryDate, entry.DueDate, entry.Status));
        Assert.Contains("Customer invoice posted: INV-1", entry.Notes, StringComparison.Ordinal);
        Assert.Equal(invoice.TenantId, entry.TenantId);
    }

    [Fact]
    public async Task Sync_UsesTheDueDateAndTheCollectedAmountOfTheInvoice()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 100m, due: Day.AddDays(7), paid: 40m);

        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);

        var entry = Assert.Single(Ledger);
        Assert.Equal((Day.AddDays(7), 40m, CustomerLedgerEntry.StatusPartiallyCleared), (entry.DueDate, entry.ClearedAmount, entry.Status));
    }

    [Fact]
    public async Task Sync_PostsCreditNotesAsCreditsThatAreClearedAtOnce()
    {
        var note = _scenario.AddInvoice("CN-1", gross: 50m, type: InvoiceTypes.CreditNote, posted: true);

        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);

        var entry = Assert.Single(Ledger);
        Assert.Equal((CustomerLedgerEntry.TypeCreditNote, 0m, 50m, -50m, CustomerLedgerEntry.StatusCleared), (entry.EntryType, entry.DebitAmount, entry.CreditAmount, entry.BalanceAfter, entry.Status));
        Assert.Equal(note.Date, entry.DueDate);
        Assert.Contains("Credit note issued: CN-1", entry.Notes, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sync_PostsThePaymentsAfterTheirInvoiceAndKeepsARunningBalance()
    {
        var invoice = _scenario.AddInvoice("INV-1", gross: 100m, paid: 30m);
        var payment = _scenario.AddPayment(invoice, 30m);

        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);

        Assert.Equal(2, Ledger.Count);
        var entry = Ledger.Single(e => string.Equals(e.EntryType, CustomerLedgerEntry.TypePayment, StringComparison.Ordinal));
        Assert.Equal((30m, 70m, invoice.InvoiceNumber, CustomerLedgerEntry.StatusCleared, invoice.Id), (entry.CreditAmount, entry.BalanceAfter, entry.DocumentReference, entry.Status, entry.InvoiceId));
        Assert.Contains("Customer payment received: INV-1", entry.Notes, StringComparison.Ordinal);
        Assert.Equal(payment.PaidAt, entry.EntryDate);
    }

    [Fact]
    public async Task Sync_PrefersThePaymentReferenceAndSkipsBankFees()
    {
        var invoice = _scenario.AddInvoice("INV-1", gross: 100m);
        var payment = _scenario.AddPayment(invoice, 10m);
        payment.SetDetails(paymentMethod: null, "WIRE-9", notes: null);
        var fee = _scenario.AddPayment(invoice, 2m);
        fee.MarkAsBankFee();

        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);

        Assert.Equal(2, Ledger.Count);
        Assert.Contains(Ledger, e => string.Equals(e.DocumentReference, "WIRE-9", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Sync_SkipsProformasSelfInvoicesDraftsAndOtherCustomers()
    {
        _ = _scenario.AddInvoice("PF-1", type: InvoiceTypes.Proforma);
        _scenario.AddInvoice("SELF-1").MarkSelfInvoice("TD16", Guid.NewGuid(), vatNature: null);
        _ = _scenario.AddInvoice("OTHER-1", contact: Guid.NewGuid());
        _scenario.Harness.Invoices.Items.Add(new Invoice(_scenario.Customer, "DRAFT-1", InvoiceTypes.Standard, Day, "EUR"));

        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);

        Assert.Empty(Ledger);
    }

    [Fact]
    public async Task Sync_RunsOncePerCustomer()
    {
        _ = _scenario.AddInvoice("INV-1");
        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);
        _ = _scenario.AddInvoice("INV-2");

        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);

        Assert.Single(Ledger);
    }

    [Fact]
    public async Task Sync_IsIdempotentAcrossInstancesAndRefreshesWhatWasCollected()
    {
        var invoice = _scenario.AddInvoice("INV-1", gross: 100m, due: Day.AddDays(7));
        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);
        invoice.ApplyCollected(100m);
        var sales = _scenario.Sales;
        var later = new CustomerLedgerSynchronizer(_scenario.Harness.Invoices, _scenario.Harness.Payments, _scenario.Harness.Ledger, sales.UnitOfWork.Object, sales.Clock.Object);

        await later.SyncAsync(_scenario.Customer, CancellationToken.None);

        var entry = Assert.Single(Ledger);
        Assert.Equal((100m, CustomerLedgerEntry.StatusCleared), (entry.ClearedAmount, entry.Status));
    }

    [Fact]
    public async Task Sync_LeavesAnUnchangedEntryAndAnEntryOfAnInvoiceThatLeftTheLedgerAlone()
    {
        var invoice = _scenario.AddInvoice("INV-1", gross: 100m, paid: 20m);
        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);
        var sales = _scenario.Sales;
        var later = new CustomerLedgerSynchronizer(_scenario.Harness.Invoices, _scenario.Harness.Payments, _scenario.Harness.Ledger, sales.UnitOfWork.Object, sales.Clock.Object);

        await later.SyncAsync(_scenario.Customer, CancellationToken.None);
        Assert.Equal(20m, Assert.Single(Ledger).ClearedAmount);

        _ = _scenario.Harness.Invoices.Items.Remove(invoice);
        var last = new CustomerLedgerSynchronizer(_scenario.Harness.Invoices, _scenario.Harness.Payments, _scenario.Harness.Ledger, sales.UnitOfWork.Object, sales.Clock.Object);
        await last.SyncAsync(_scenario.Customer, CancellationToken.None);
        Assert.Equal(20m, Assert.Single(Ledger).ClearedAmount);
    }

    [Fact]
    public async Task Sync_SkipsSavingWhenThereAreNoChanges()
    {
        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);

        Assert.Empty(Ledger);
        _scenario.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Sync_WithPersistFalseStagesEntriesAndReturnsRefreshedClearedAmountsWithoutSaving()
    {
        var invoice = _scenario.AddInvoice("INV-1", gross: 100m, due: Day.AddDays(7));

        var initial = await Synchronizer.SyncAsync(_scenario.Customer, persist: false, CancellationToken.None);

        var staged = Assert.Single(initial);
        Assert.Single(Ledger);
        Assert.Equal(0m, staged.ClearedAmount);
        _scenario.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);

        invoice.ApplyCollected(100m);
        var sales = _scenario.Sales;
        var later = new CustomerLedgerSynchronizer(_scenario.Harness.Invoices, _scenario.Harness.Payments, _scenario.Harness.Ledger, sales.UnitOfWork.Object, sales.Clock.Object);

        var refreshed = await later.SyncAsync(_scenario.Customer, persist: false, CancellationToken.None);

        var entry = Assert.Single(refreshed);
        Assert.Equal((100m, CustomerLedgerEntry.StatusCleared), (entry.ClearedAmount, entry.Status));
        sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
