// <copyright file="ReceivablesCoreLedgerEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class ReceivablesCoreLedgerEntitiesTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Today = new(2026, 6, 15);

    [Fact]
    public void LedgerEntry_InvoiceIsClearedByCollections()
    {
        var entry = new CustomerLedgerEntry(Guid.NewGuid(), "CLE-1", Today, CustomerLedgerEntry.TypeInvoice);

        entry.Fill(Details(100m, 0m));

        Assert.Equal((CustomerLedgerEntry.StatusOpen, 100m), (entry.Status, entry.OutstandingAmount));
        entry.Clear(40m, Now);
        Assert.Equal((CustomerLedgerEntry.StatusPartiallyCleared, 60m, null), (entry.Status, entry.OutstandingAmount, entry.ClearedAt));
        entry.Clear(500m, Now);
        Assert.Equal((CustomerLedgerEntry.StatusCleared, 100m, 0m, Now), (entry.Status, entry.ClearedAmount, entry.OutstandingAmount, entry.ClearedAt));
        entry.Clear(500m, Now.AddDays(1));
        Assert.Equal(Now, entry.ClearedAt);
        entry.Clear(0m, Now);
        Assert.Equal((CustomerLedgerEntry.StatusOpen, null), (entry.Status, entry.ClearedAt));
        entry.AssignTenant(Guid.NewGuid());
        Assert.NotNull(entry.TenantId);
    }

    [Fact]
    public void LedgerEntry_CreditOnlyEntriesAreSettledAtOnce()
    {
        var entry = new CustomerLedgerEntry(Guid.NewGuid(), "CLE-2", Today, CustomerLedgerEntry.TypePayment);

        entry.Fill(Details(0m, 70m));

        Assert.Equal((CustomerLedgerEntry.StatusCleared, 70m, "INV-1", "note", "EUR"), (entry.Status, entry.ClearedAmount, entry.DocumentReference, entry.Notes, entry.Currency));
        _ = Assert.Throws<ArgumentNullException>(() => entry.Fill(null!));
    }

    [Fact]
    public void OpenItem_DescribeStartsOpenAndKeepsTheBalanceWhenRefreshed()
    {
        var customer = Guid.NewGuid();
        var item = new ReceivableOpenItem(customer, Guid.NewGuid(), 1);

        item.Describe(customer, ReceivableOpenItem.DocumentInvoice, "INV-1", "EUR", 100m, Today, Today.AddDays(30));
        item.ApplyBalance(40m, ReceivableStatus.PartiallyPaid, Today);
        item.Describe(customer, ReceivableOpenItem.DocumentDebitNote, "INV-2", "CHF", 100m, Today, Today.AddDays(10));

        Assert.Equal((100m, 40m, "partially_paid", "CHF", "debit_note", "INV-2"), (item.OriginalAmount, item.OpenAmount, item.Status, item.Currency, item.DocumentType, item.DocumentNumber));
        Assert.True(item.IsOpen);
        Assert.Equal(Today, item.ValueDate);
        item.AssignTenant(customer);
        Assert.Equal(customer, item.TenantId);
    }

    [Fact]
    public void OpenItem_StatusFollowsTheDueDateAndTheWriteOff()
    {
        var item = new ReceivableOpenItem(Guid.NewGuid(), invoiceId: null, 1);
        item.Describe(item.CustomerId, ReceivableOpenItem.DocumentInvoice, null, "EUR", 100m, Today, Today);

        Assert.Equal(("open", 0, "overdue", 5), (item.EffectiveStatus(Today), item.DaysPastDue(Today), item.EffectiveStatus(Today.AddDays(5)), item.DaysPastDue(Today.AddDays(5))));
        Assert.Equal(0, item.DaysPastDue(Today.AddDays(-5)));
        item.ApplyBalance(50m, ReceivableStatus.Disputed, null);
        Assert.Equal("disputed", item.EffectiveStatus(Today.AddDays(5)));
        item.ApplyBalance(0m, ReceivableStatus.WrittenOff, null);
        Assert.False(item.IsOpen);
        Assert.True(item.IsWrittenOff);
        var record = item.ToCalculatorItem(Today);
        Assert.Equal((string.Empty, ReceivableStatus.WrittenOff, 0), (record.DocumentNumber, record.Status, record.DaysPastDue));
    }

    [Fact]
    public void OpenItem_DisputeIsOpenedAndCleared()
    {
        var item = new ReceivableOpenItem(Guid.NewGuid(), Guid.NewGuid(), 1);

        item.SetDispute(disputed: true, "Wrong price", Now);
        Assert.Equal(("Wrong price", Now), (item.DisputeReason, item.DisputedAt));
        item.SetDispute(disputed: false, "ignored", Now);
        Assert.Equal((null, null), (item.DisputeReason, item.DisputedAt));
    }

    [Fact]
    public void Settlement_RecordsItsSourceAndIsReversed()
    {
        var user = Guid.NewGuid();
        var source = Guid.NewGuid();
        var settlement = new ReceivableSettlement(Guid.NewGuid(), "payment", ReceivableSettlement.OriginManual, 25m, Today);

        settlement.Record(source, "REF", "notes", user);
        Assert.False(settlement.IsReversed);
        settlement.Reverse(Now, user);

        Assert.Equal((source, "REF", "notes", user), (settlement.SourceId, settlement.SourceReference, settlement.Notes, settlement.AllocatedBy));
        Assert.Equal((true, Now, user), (settlement.IsReversed, settlement.ReversedAt, settlement.ReversedBy));
        settlement.AssignTenant(user);
        Assert.Equal(user, settlement.TenantId);
    }

    [Fact]
    public void Dispatch_StartsQueuedAndRemembersTheRequester()
    {
        var user = Guid.NewGuid();
        var dispatch = new CustomerStatementDispatch(Guid.NewGuid(), Today, Today.AddDays(1), "a@b.ch", "en");

        dispatch.RequestedByUser(user);
        dispatch.AssignTenant(user);

        Assert.Equal((CustomerStatementDispatch.StatusQueued, user, "a@b.ch", "en", null, null), (dispatch.Status, dispatch.RequestedBy, dispatch.Recipient, dispatch.Locale, dispatch.Error, dispatch.SentAt));
        Assert.Equal((Today, Today.AddDays(1), user), (dispatch.PeriodFrom, dispatch.PeriodTo, dispatch.TenantId));
    }

    [Fact]
    public void ProvisionPosting_ComputesTheAdjustmentAndKeepsTheBreakdown()
    {
        var journal = Guid.NewGuid();
        var posting = new ReceivableProvisionPosting(Today, "EUR", 150.005m, 100m);

        posting.SetBreakdown("[]");
        posting.LinkJournalEntry(journal);
        posting.AssignTenant(journal);

        Assert.Equal((50.01m, "[]", journal, "EUR", Today), (posting.AdjustmentAmount, posting.Breakdown, posting.JournalEntryId, posting.Currency, posting.AsOf));
        Assert.Equal((150.005m, 100m, journal), (posting.TotalProvision, posting.PreviousProvision, posting.TenantId));
    }

    [Fact]
    public void ProvisionRate_ChangesItsRate()
    {
        var rate = new ReceivableProvisionRate("1_30", 5m);

        rate.ChangeRate(7.5m);
        rate.AssignTenant(Guid.NewGuid());

        Assert.Equal(("1_30", 7.5m), (rate.BucketKey, rate.RatePercent));
        Assert.NotNull(rate.TenantId);
    }

    [Fact]
    public void LinkJournalEntry_KeepsTheEntryOfTheGeneralLedger()
    {
        var entry = new CustomerLedgerEntry(Guid.NewGuid(), "CLE-1", Today, CustomerLedgerEntry.TypeInvoice);
        var journal = Guid.NewGuid();

        entry.LinkJournalEntry(journal);

        Assert.Equal(journal, entry.GlJournalEntryId);
    }

    private static CustomerLedgerEntryDetails Details(decimal debit, decimal credit) =>
        new(Guid.NewGuid(), Today, "INV-1", debit, credit, 10m, "EUR", 1m, "note");
}
