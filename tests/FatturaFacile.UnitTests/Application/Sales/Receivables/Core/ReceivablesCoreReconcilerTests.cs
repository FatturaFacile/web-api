// <copyright file="ReceivablesCoreReconcilerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Core;

public sealed class ReceivablesCoreReconcilerTests
{
    private static readonly DateOnly Day = SalesFixtures.Today;
    private readonly ReceivablesCoreScenario _scenario = new();

    private ReceivableReconciler Reconciler => _scenario.Harness.Reconciler;

    [Fact]
    public async Task Allocate_AppliesAPaymentAndTracksThePartialBalance()
    {
        var item = _scenario.AddItem(100m);
        var user = Guid.NewGuid();

        var allocation = await Reconciler.AllocateAsync(Input(item.Id), user, CancellationToken.None);

        Assert.Equal((40m, "payment", ReceivableSettlement.OriginManual, user, item.TenantId), (allocation.Amount, allocation.SourceType, allocation.Origin, allocation.AllocatedBy, allocation.TenantId));
        Assert.Equal((60m, "partially_paid", Day), (item.OpenAmount, item.Status, item.ValueDate));
        Assert.Single(_scenario.Harness.Settlements.Added);
    }

    [Fact]
    public async Task Allocate_ClosesTheItemWhenFullyPaidAndRefusesAFurtherAllocation()
    {
        var item = _scenario.AddItem(100m);

        _ = await Reconciler.AllocateAsync(Input(item.Id, amount: 100m), userId: null, CancellationToken.None);

        Assert.Equal((0m, "paid"), (item.OpenAmount, item.Status));
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.AllocateAsync(Input(item.Id, amount: 1m), userId: null, CancellationToken.None));
        Assert.True(error.Errors.ContainsKey("receivable_item_id"));
    }

    [Fact]
    public async Task Allocate_RefusesAnAmountAboveTheOpenAmount()
    {
        var item = _scenario.AddItem(100m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.AllocateAsync(Input(item.Id, amount: 100.01m), userId: null, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("amount"));
        Assert.Empty(_scenario.Harness.Settlements.Added);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task Allocate_RefusesAnAmountThatIsNotPositive(int amount)
    {
        var item = _scenario.AddItem(100m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.AllocateAsync(Input(item.Id, amount: amount), userId: null, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("amount"));
    }

    [Fact]
    public async Task Allocate_RefusesAnUnknownItemAndANullInput()
    {
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Reconciler.AllocateAsync(Input(Guid.NewGuid()), userId: null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Reconciler.AllocateAsync(null!, userId: null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Reconciler.AllocateManyAsync(null!, userId: null, CancellationToken.None));
    }

    [Fact]
    public async Task Allocate_TruncatesALongReferenceAndDropsABlankOne()
    {
        var item = _scenario.AddItem(100m);

        var longRef = await Reconciler.AllocateAsync(Input(item.Id, amount: 1m, reference: new string('R', 150)), userId: null, CancellationToken.None);
        var blank = await Reconciler.AllocateAsync(Input(item.Id, amount: 1m, reference: "   "), userId: null, CancellationToken.None);

        Assert.Equal(ReceivableSettlement.ReferenceMaxLength, longRef.SourceReference!.Length);
        Assert.Null(blank.SourceReference);
    }

    [Fact]
    public async Task Allocate_ADebitAdjustmentRaisesTheOpenAmountEvenOnAClosedItem()
    {
        var item = _scenario.AddItem(100m);
        _ = await Reconciler.AllocateAsync(Input(item.Id, amount: 100m), userId: null, CancellationToken.None);

        var adjustment = await Reconciler.AllocateAsync(Input(item.Id, "debit_adjustment", 30m), userId: null, CancellationToken.None);

        Assert.Equal(-30m, adjustment.Amount);
        Assert.Equal((30m, "partially_paid"), (item.OpenAmount, item.Status));
    }

    [Fact]
    public async Task Allocate_AWriteOffMarksTheItemWrittenOffWhenNothingWasCollected()
    {
        var item = _scenario.AddItem(100m);

        _ = await Reconciler.AllocateAsync(Input(item.Id, "write_off", 100m), userId: null, CancellationToken.None);

        Assert.Equal((0m, "written_off"), (item.OpenAmount, item.Status));
        Assert.True(item.IsWrittenOff);
    }

    [Fact]
    public async Task Allocate_AWriteOffAfterPaymentsReadsAsPaidWhenThePaymentsDominate()
    {
        var item = _scenario.AddItem(100m);
        _ = await Reconciler.AllocateAsync(Input(item.Id, amount: 90m), userId: null, CancellationToken.None);

        _ = await Reconciler.AllocateAsync(Input(item.Id, "write_off", 10m), userId: null, CancellationToken.None);

        Assert.Equal("paid", item.Status);
    }

    [Fact]
    public async Task Allocate_ManyCreatesOneSettlementForEachInput()
    {
        var first = _scenario.AddItem(100m, sequence: 1);
        var second = _scenario.AddItem(50m, sequence: 2);

        var created = await Reconciler.AllocateManyAsync([Input(first.Id, amount: 10m), Input(second.Id, "discount", 5m)], userId: null, CancellationToken.None);

        Assert.Equal(["payment", "discount"], created.Select(s => s.SourceType));
        Assert.Equal((90m, 45m), (first.OpenAmount, second.OpenAmount));
    }

    [Fact]
    public async Task Allocate_ACreditNoteMustBelongToTheCustomerAndHaveAmountLeft()
    {
        var item = _scenario.AddItem(100m);
        var note = _scenario.AddInvoice("CN-1", gross: 60m, type: InvoiceTypes.CreditNote, posted: true);
        var other = _scenario.AddInvoice("CN-2", gross: 60m, type: InvoiceTypes.CreditNote, posted: true, contact: Guid.NewGuid());
        var regular = _scenario.AddInvoice("INV-9", gross: 60m);

        foreach (var source in new Guid?[] { null, Guid.NewGuid(), other.Id, regular.Id })
        {
            var invalid = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.AllocateAsync(Input(item.Id, "credit_note", 10m, source), userId: null, CancellationToken.None));
            Assert.True(invalid.Errors.ContainsKey("source_id"));
        }

        var tooMuch = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.AllocateAsync(Input(item.Id, "credit_note", 61m, note.Id), userId: null, CancellationToken.None));
        Assert.True(tooMuch.Errors.ContainsKey("amount"));

        _ = await Reconciler.AllocateAsync(Input(item.Id, "credit_note", 50m, note.Id), userId: null, CancellationToken.None);
        var remaining = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.AllocateAsync(Input(item.Id, "credit_note", 11m, note.Id), userId: null, CancellationToken.None));

        Assert.True(remaining.Errors.ContainsKey("amount"));
        Assert.Equal(50m, item.OpenAmount);
    }

    [Fact]
    public async Task Allocate_ACreditNoteAlreadyAppliedToInvoicesHasLessAvailable()
    {
        var item = _scenario.AddItem(100m);
        var note = _scenario.AddInvoice("CN-1", gross: 60m, type: InvoiceTypes.CreditNote, posted: true);
        _scenario.Harness.Applications.Items.Add(new InvoiceCreditApplication(note.Id, Guid.NewGuid(), 55m, Day));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.AllocateAsync(Input(item.Id, "credit_note", 6m, note.Id), userId: null, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("amount"));
        _ = await Reconciler.AllocateAsync(Input(item.Id, "credit_note", 5m, note.Id), userId: null, CancellationToken.None);
        Assert.Equal(95m, item.OpenAmount);
    }

    [Fact]
    public async Task Allocate_APaymentFromTheLedgerMustBeAvailableAndCoverTheAmount()
    {
        var item = _scenario.AddItem(100m);
        var payment = _scenario.AddFreePayment(30m);

        var missing = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.AllocateAsync(Input(item.Id, amount: 10m, source: Guid.NewGuid()), userId: null, CancellationToken.None));
        Assert.True(missing.Errors.ContainsKey("source_id"));
        var tooMuch = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.AllocateAsync(Input(item.Id, amount: 31m, source: payment.Id), userId: null, CancellationToken.None));
        Assert.True(tooMuch.Errors.ContainsKey("amount"));

        var allocation = await Reconciler.AllocateAsync(Input(item.Id, amount: 20m, source: payment.Id), userId: null, CancellationToken.None);

        Assert.Equal(payment.Id, allocation.SourceId);
        var left = await Reconciler.UnreconciledPaymentsAsync(_scenario.Customer, CancellationToken.None);
        Assert.Equal(10m, Assert.Single(left).Unallocated);
    }

    [Fact]
    public async Task UnreconciledPayments_ListsThePaymentsWithAnAmountLeftInDateOrder()
    {
        var later = _scenario.AddFreePayment(50m, "CLE-FREE-2");
        var earlier = _scenario.AddFreePayment(20m, "CLE-FREE-1");
        var used = _scenario.AddFreePayment(10m, "CLE-FREE-3");
        var item = _scenario.AddItem(100m);
        _ = await Reconciler.AllocateAsync(Input(item.Id, amount: 10m, source: used.Id), userId: null, CancellationToken.None);

        var rows = await Reconciler.UnreconciledPaymentsAsync(_scenario.Customer, CancellationToken.None);

        Assert.Equal([later.Id, earlier.Id], rows.Select(r => r.LedgerEntryId));
        Assert.Equal([50m, 20m], rows.Select(r => r.Amount));
        Assert.All(rows, r => Assert.Equal("EUR", r.Currency));
        Assert.Empty(await Reconciler.UnreconciledPaymentsAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task Reverse_RestoresTheOpenAmountAndRefusesASecondReversal()
    {
        var item = _scenario.AddItem(100m);
        var allocation = await Reconciler.AllocateAsync(Input(item.Id, amount: 40m), userId: null, CancellationToken.None);
        var user = Guid.NewGuid();

        var reversed = await Reconciler.ReverseAsync(allocation.Id, user, CancellationToken.None);

        Assert.Equal((true, user, 100m, "open"), (reversed.IsReversed, reversed.ReversedBy, item.OpenAmount, item.Status));
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.ReverseAsync(allocation.Id, user, CancellationToken.None));
        Assert.True(error.Errors.ContainsKey("allocation"));
    }

    [Fact]
    public async Task Reverse_RefusesUnknownAllocationsMirrorsAndOrphans()
    {
        var item = _scenario.AddItem(100m);
        var mirror = _scenario.AddSettlement(item, "payment", ReceivableSettlement.OriginSync, 10m);
        var orphan = new ReceivableSettlement(Guid.NewGuid(), "payment", ReceivableSettlement.OriginManual, 5m, Day);
        _scenario.Harness.Settlements.Items.Add(orphan);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Reconciler.ReverseAsync(Guid.NewGuid(), userId: null, CancellationToken.None));
        var sync = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.ReverseAsync(mirror.Id, userId: null, CancellationToken.None));
        Assert.True(sync.Errors.ContainsKey("allocation"));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Reconciler.ReverseAsync(orphan.Id, userId: null, CancellationToken.None));
    }

    [Fact]
    public async Task Reverse_ADebitAdjustmentCannotExceedTheOpenAmount()
    {
        var item = _scenario.AddItem(100m);
        var adjustment = _scenario.AddSettlement(item, "debit_adjustment", ReceivableSettlement.OriginManual, -30m);
        item.ApplyBalance(10m, ReceivableStatus.PartiallyPaid, null);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.ReverseAsync(adjustment.Id, userId: null, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("allocation"));
        item.ApplyBalance(40m, ReceivableStatus.PartiallyPaid, null);
        _ = await Reconciler.ReverseAsync(adjustment.Id, userId: null, CancellationToken.None);
        Assert.Equal(100m, item.OpenAmount);
    }

    [Fact]
    public async Task Mirror_CreatesASyncSettlementForTheCollectedAmount()
    {
        var item = _scenario.AddItem(100m);

        await Reconciler.MirrorPaidTotalAsync(item, 30m, valueDate: null, CancellationToken.None);

        var mirror = Assert.Single(_scenario.Harness.Settlements.Added);
        Assert.Equal((ReceivableSettlement.OriginSync, 30m, item.InvoiceId, item.DocumentNumber), (mirror.Origin, mirror.Amount, mirror.SourceId, mirror.SourceReference));
        Assert.Equal((70m, DateOnly.FromDateTime(SalesFixtures.Now)), (item.OpenAmount, mirror.ValueDate));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Reconciler.MirrorPaidTotalAsync(null!, 1m, valueDate: null, CancellationToken.None));
    }

    [Fact]
    public async Task Mirror_KeepsAnUnchangedTotalAndAddsOnlyTheDifference()
    {
        var item = _scenario.AddItem(100m);
        await Reconciler.MirrorPaidTotalAsync(item, 30m, Day, CancellationToken.None);

        await Reconciler.MirrorPaidTotalAsync(item, 30m, Day, CancellationToken.None);
        Assert.Single(_scenario.Harness.Settlements.Added);

        await Reconciler.MirrorPaidTotalAsync(item, 50m, Day, CancellationToken.None);
        Assert.Equal([30m, 20m], _scenario.Harness.Settlements.Added.Select(s => s.Amount));
        Assert.Equal((50m, "partially_paid"), (item.OpenAmount, item.Status));
    }

    [Fact]
    public async Task Mirror_ReversesTheSyncRowsWhenTheCollectedTotalFalls()
    {
        var item = _scenario.AddItem(100m);
        await Reconciler.MirrorPaidTotalAsync(item, 60m, Day, CancellationToken.None);

        await Reconciler.MirrorPaidTotalAsync(item, 20m, Day, CancellationToken.None);

        Assert.True(_scenario.Harness.Settlements.Added[0].IsReversed);
        Assert.Equal((80m, 20m), (item.OpenAmount, _scenario.Harness.Settlements.Added[1].Amount));
    }

    [Fact]
    public async Task Mirror_NeverExceedsTheOriginalAmountAfterManualAllocations()
    {
        var item = _scenario.AddItem(100m);
        _ = await Reconciler.AllocateAsync(Input(item.Id, amount: 80m), userId: null, CancellationToken.None);

        await Reconciler.MirrorPaidTotalAsync(item, 50m, Day, CancellationToken.None);

        Assert.Equal(20m, _scenario.Harness.Settlements.Added[1].Amount);
        Assert.Equal((0m, "paid"), (item.OpenAmount, item.Status));
    }

    [Fact]
    public async Task Mirror_AddsNothingWhenManualAllocationsAlreadyCoverTheItem()
    {
        var item = _scenario.AddItem(100m);
        _ = await Reconciler.AllocateAsync(Input(item.Id, amount: 100m), userId: null, CancellationToken.None);

        await Reconciler.MirrorPaidTotalAsync(item, 40m, Day, CancellationToken.None);

        Assert.Single(_scenario.Harness.Settlements.Added);
    }

    [Fact]
    public async Task Dispute_MarksAnOpenItemAndClearsItAgain()
    {
        var item = _scenario.AddItem(100m);

        var disputed = await Reconciler.SetDisputedAsync(item.Id, disputed: true, "Wrong price", CancellationToken.None);

        Assert.Equal(("disputed", "Wrong price"), (disputed.Status, disputed.DisputeReason));
        var cleared = await Reconciler.SetDisputedAsync(item.Id, disputed: false, reason: null, CancellationToken.None);
        Assert.Equal(("open", null), (cleared.Status, cleared.DisputeReason));
    }

    [Fact]
    public async Task Dispute_RefusesUnknownAndClosedItems()
    {
        var item = _scenario.AddItem(100m);
        _ = await Reconciler.AllocateAsync(Input(item.Id, amount: 100m), userId: null, CancellationToken.None);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Reconciler.SetDisputedAsync(Guid.NewGuid(), disputed: true, reason: null, CancellationToken.None));
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Reconciler.SetDisputedAsync(item.Id, disputed: true, reason: null, CancellationToken.None));
        Assert.True(error.Errors.ContainsKey("receivable_item_id"));
    }

    [Fact]
    public async Task Recompute_DerivesTheBalanceFromTheLiveSettlements()
    {
        var item = _scenario.AddItem(100m);
        _ = _scenario.AddSettlement(item, "payment", ReceivableSettlement.OriginManual, 25m);
        var reversed = _scenario.AddSettlement(item, "payment", ReceivableSettlement.OriginManual, 50m);
        reversed.Reverse(SalesFixtures.Now, by: null);

        var result = await Reconciler.RecomputeAsync(item, CancellationToken.None);

        Assert.Equal((75m, "partially_paid", Day.AddDays(-3)), (result.OpenAmount, result.Status, result.ValueDate));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Reconciler.RecomputeAsync(null!, CancellationToken.None));
    }

    private static AllocationInput Input(Guid item, string type = "payment", decimal amount = 40m, Guid? source = null, string? reference = "REF", string? notes = "n") =>
        new(item, type, amount, Day, source, reference, notes);
}
