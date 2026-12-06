// <copyright file="ReceivablesCoreItemSynchronizerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Core;

public sealed class ReceivablesCoreItemSynchronizerTests
{
    private static readonly DateOnly Day = SalesFixtures.Today;
    private readonly ReceivablesCoreScenario _scenario = new();

    private ReceivableItemSynchronizer Synchronizer => _scenario.Harness.Synchronizer;

    [Fact]
    public void IsReceivable_AcceptsIssuedCustomerInvoicesOnly()
    {
        var approved = _scenario.AddInvoice("INV-1");
        var posted = _scenario.AddInvoice("INV-2", posted: true);
        var note = _scenario.AddInvoice("CN-1", type: InvoiceTypes.CreditNote, posted: true);
        var proforma = _scenario.AddInvoice("PF-1", type: InvoiceTypes.Proforma);
        var selfInvoice = _scenario.AddInvoice("SELF-1");
        selfInvoice.MarkSelfInvoice("TD16", Guid.NewGuid(), vatNature: null);
        var draft = new Invoice(_scenario.Customer, "INV-D", InvoiceTypes.Standard, Day, "EUR");

        Assert.True(ReceivableItemSynchronizer.IsReceivable(approved));
        Assert.True(ReceivableItemSynchronizer.IsReceivable(posted));
        Assert.False(ReceivableItemSynchronizer.IsReceivable(note));
        Assert.False(ReceivableItemSynchronizer.IsReceivable(proforma));
        Assert.False(ReceivableItemSynchronizer.IsReceivable(selfInvoice));
        Assert.False(ReceivableItemSynchronizer.IsReceivable(draft));
        Assert.True(ReceivableItemSynchronizer.IsIssued(note));
        Assert.False(ReceivableItemSynchronizer.IsIssued(draft));
        _ = Assert.Throws<ArgumentNullException>(() => ReceivableItemSynchronizer.IsReceivable(null!));
        _ = Assert.Throws<ArgumentNullException>(() => ReceivableItemSynchronizer.IsIssued(null!));
    }

    [Fact]
    public async Task Sync_OpensAnItemForEachIssuedInvoiceOfTheCustomer()
    {
        var invoice = _scenario.AddInvoice("INV-1", gross: 122m, due: Day.AddDays(10));
        _ = _scenario.AddInvoice("INV-OTHER", contact: Guid.NewGuid());

        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);

        var item = Assert.Single(_scenario.Harness.Items.Items);
        Assert.Equal((invoice.Id, _scenario.Customer, "invoice", "INV-1", "EUR"), (item.InvoiceId, item.CustomerId, item.DocumentType, item.DocumentNumber, item.Currency));
        Assert.Equal((122m, 122m, Day.AddDays(10), invoice.Date, "open"), (item.OriginalAmount, item.OpenAmount, item.DueDate, item.IssueDate, item.Status));
        Assert.Equal(invoice.TenantId, item.TenantId);
    }

    [Fact]
    public async Task Sync_MirrorsWhatWasCollectedAndFallsBackToTheIssueDateWithoutADueDate()
    {
        var invoice = _scenario.AddInvoice("INV-1", gross: 122m, paid: 22m);

        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);

        var item = Assert.Single(_scenario.Harness.Items.Items);
        Assert.Equal((100m, "partially_paid", invoice.Date), (item.OpenAmount, item.Status, item.DueDate));
        Assert.Equal(22m, Assert.Single(_scenario.Harness.Settlements.Added).Amount);
    }

    [Fact]
    public async Task Sync_ReadsADebitNoteAsSuch()
    {
        var invoice = _scenario.AddInvoice("DN-1");
        invoice.MarkSelfInvoice(ReceivableItemSynchronizer.DebitNoteDocumentType, Guid.NewGuid(), vatNature: null);

        await Synchronizer.SyncAsync(null, CancellationToken.None);

        Assert.Equal("debit_note", Assert.Single(_scenario.Harness.Items.Items).DocumentType);
    }

    [Fact]
    public async Task Sync_SkipsProformasCreditNotesAndSelfInvoices()
    {
        _ = _scenario.AddInvoice("PF-1", type: InvoiceTypes.Proforma);
        _ = _scenario.AddInvoice("CN-1", type: InvoiceTypes.CreditNote, posted: true);
        _scenario.AddInvoice("SELF-1").MarkSelfInvoice("TD16", Guid.NewGuid(), vatNature: null);

        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);

        Assert.Empty(_scenario.Harness.Items.Items);
    }

    [Fact]
    public async Task Sync_RunsOncePerCustomerAndOnceForAll()
    {
        _ = _scenario.AddInvoice("INV-1");
        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);
        _ = _scenario.AddInvoice("INV-2");

        await Synchronizer.SyncAsync(_scenario.Customer, CancellationToken.None);
        Assert.Single(_scenario.Harness.Items.Items);

        await Synchronizer.SyncAsync(null, CancellationToken.None);
        Assert.Equal(2, _scenario.Harness.Items.Items.Count);

        _ = _scenario.AddInvoice("INV-3");
        await Synchronizer.SyncAsync(null, CancellationToken.None);
        await Synchronizer.SyncAsync(Guid.NewGuid(), CancellationToken.None);
        Assert.Equal(2, _scenario.Harness.Items.Items.Count);
    }

    [Fact]
    public async Task SyncInvoice_RefreshesTheItemAndRemovesTheOnesOutsideTheSchedule()
    {
        var invoice = _scenario.AddInvoice("INV-1", gross: 122m);
        var existing = _scenario.AddItem(50m, sequence: 1, invoice: invoice.Id);
        var stale = _scenario.AddItem(10m, sequence: 2, invoice: invoice.Id);

        await Synchronizer.SyncInvoiceAsync(invoice, CancellationToken.None);

        Assert.Equal(122m, existing.OriginalAmount);
        Assert.DoesNotContain(stale, _scenario.Harness.Items.Items);
        Assert.Single(_scenario.Harness.Items.Items);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Synchronizer.SyncInvoiceAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task SyncInvoice_UsesTheStoredInstallmentsOfTheInvoice()
    {
        var invoice = _scenario.AddInvoice("INV-1", gross: 100m, paid: 60m);
        _scenario.Harness.Installments.Items.Add(new InvoiceInstallment(invoice.Id, 1, Day.AddDays(5), 40m));
        _scenario.Harness.Installments.Items.Add(new InvoiceInstallment(invoice.Id, 2, Day.AddDays(35), 60m));

        await Synchronizer.SyncInvoiceAsync(invoice, CancellationToken.None);

        var items = _scenario.Harness.Items.Items.OrderBy(i => i.Sequence).ToList();
        Assert.Equal([(40m, 0m), (60m, 40m)], items.Select(i => (i.OriginalAmount, i.OpenAmount)));
        Assert.Equal([Day.AddDays(5), Day.AddDays(35)], items.Select(i => i.DueDate));
    }
}
