// <copyright file="PayableBatchHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class PayableBatchHandlerTests : IDisposable
{
    private readonly PayablesHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Preview_ProposesTheDueInvoicesWithoutSavingAnything()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 200m, due: "2027-05-01");

        var preview = await _harness.Send(new PreviewPayableBatchQuery(PayablesHarness.Criteria(cutoff: "2026-12-31")));

        Assert.Equal(["A-1"], preview.Candidates.Select(c => c.DocumentNumber));
        Assert.Empty(preview.CreditNotes);
        Assert.Equal(("preview", "draft", 122m), (preview.Batch.Id, preview.Batch.Status, preview.Batch.Totals.GrossAmount));
        Assert.Empty(_harness.Repository<PayablePaymentRun>().Items);
    }

    [Fact]
    public async Task Preview_ReportsTheInvoicesLeftOutAndTheCreditNotes()
    {
        var supplier = _harness.AddSupplier("Acme");
        var noIban = _harness.AddSupplier("No bank", iban: null);
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(noIban.Id, "N-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "CN-1", 30m, documentType: "TD04");

        var preview = await _harness.Send(new PreviewPayableBatchQuery(PayablesHarness.Criteria()));

        var excluded = Assert.Single(preview.Excluded);
        Assert.Equal("blocked", excluded.Reason);
        Assert.Equal(["A-1"], preview.Candidates.Select(c => c.DocumentNumber));
        Assert.Equal(["CN-1"], preview.CreditNotes.Select(c => c.DocumentNumber));
        Assert.Equal(36.6m, preview.Batch.Totals.SetOffAmount);
    }

    [Fact]
    public async Task Create_SavesTheRunAndReservesTheItems()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 200m);

        var batch = await _harness.CreateBatchAsync();

        Assert.Equal(("draft", 366m, 1, 2), (batch.Status, batch.Totals.NetAmount, batch.Totals.Transfers, batch.Totals.Lines));
        Assert.False(string.IsNullOrEmpty(batch.Number));
        var transfer = Assert.Single(batch.Transfers);
        Assert.Equal(("CH9300762011623852957", "Acme", 2), (transfer.Iban, transfer.SupplierName, transfer.Lines.Count));
        Assert.Single(_harness.Repository<PayablePaymentRun>().Items);
        Assert.Equal(2, _harness.Repository<PayablePaymentRunItem>().Items.Count);
        Assert.All(_harness.Repository<PayableOpenItem>().Items, i => Assert.Equal(PayableItemStatuses.InProposal, i.Status));
        Assert.All(await _harness.ItemsAsync(), i => Assert.Equal(("in_batch", batch.Id), (i.Status, i.BatchId.ToString())));
    }

    [Fact]
    public async Task Create_WithTickedItems_ReservesOnlyThose()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 200m);
        var first = (await _harness.ItemsAsync(PayablesHarness.ItemFilter(search: "A-1"))).Single().Id;

        var batch = await _harness.CreateBatchAsync([first]);

        Assert.Equal(1, batch.Totals.Lines);
        Assert.Equal(["in_batch", "open"], (await _harness.ItemsAsync()).Select(i => i.Status).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Create_WithoutAMatchingItem_Fails()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);

        var failure = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.CreateBatchAsync([Guid.NewGuid()]));

        Assert.Equal(PayableErrors.NoItemsMatch, failure.Code);
        Assert.Empty(_harness.Repository<PayablePaymentRun>().Items);
    }

    [Fact]
    public async Task List_FiltersByStatusAndPages()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 100m);
        var ids = (await _harness.ItemsAsync()).Select(i => i.Id).ToArray();
        var first = await _harness.CreateBatchAsync([ids[0]]);
        var second = await _harness.CreateBatchAsync([ids[1]]);
        _ = await _harness.Send(new CancelPayableBatchCommand(Guid.Parse(second.Id)));

        var all = await _harness.Send(new ListPayableBatchesQuery(GridRequest.Default, new PayableBatchesFilter(null, null, null)));
        var drafts = await _harness.Send(new ListPayableBatchesQuery(GridRequest.Default, new PayableBatchesFilter("draft", null, null)));
        var pending = await _harness.Send(new ListPayableBatchesQuery(GridRequest.Default, new PayableBatchesFilter("pending_approval", null, null)));
        var paged = await _harness.Send(new ListPayableBatchesQuery(new GridRequest { Page = 2, PerPage = 1 }, new PayableBatchesFilter(null, "1", "2")));

        Assert.Equal(2, all.Page!.Items.Count);
        Assert.Equal(first.Id, Assert.Single(drafts.Page!.Items).Id);
        Assert.Empty(pending.Page!.Items);
        Assert.Single(paged.Page!.Items);
        Assert.Equal((2, 2), (paged.Page.CurrentPage, paged.Page.Total));
    }

    [Fact]
    public async Task Show_ReturnsTheBatchOrFailsWith404()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var created = await _harness.CreateBatchAsync();

        var shown = await _harness.Send(new GetPayableBatchQuery(Guid.Parse(created.Id)));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetPayableBatchQuery(Guid.NewGuid())));

        Assert.Equal((created.Id, created.Number), (shown.Id, shown.Number));
        Assert.Equal(PayableErrors.PaymentRunNotFound, missing.Code);
    }

    [Fact]
    public async Task Run_GoesThroughSubmitApproveAndExecute()
    {
        var supplier = _harness.AddSupplier("Acme");
        var a = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var b = _harness.AddInvoice(supplier.Id, "A-2", 200m);
        var preparer = _harness.ActingUser;
        var cfo = Guid.NewGuid();
        var id = Guid.Parse((await _harness.CreateBatchAsync()).Id);

        var early = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new ExecutePayableBatchCommand(id)));
        var submitted = await _harness.Send(new SubmitPayableBatchCommand(id));
        var again = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new SubmitPayableBatchCommand(id)));
        var self = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new ApprovePayableBatchCommand(id)));
        _harness.ActingUser = cfo;
        var approved = await _harness.Send(new ApprovePayableBatchCommand(id) { Reason = new Optional<string?>("Funds available") });
        var authorized = await _harness.ItemsAsync(PayablesHarness.ItemFilter(status: "authorized"));
        _harness.ActingUser = preparer;
        var executed = await _harness.Send(new ExecutePayableBatchCommand(id));
        var paid = await _harness.ItemsAsync(PayablesHarness.ItemFilter(status: "paid"));
        var cancelAfter = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new CancelPayableBatchCommand(id)));

        Assert.Equal(PayableErrors.RunNotAuthorized, early.Code);
        Assert.Equal("pending_approval", submitted.Status);
        Assert.Equal(PayableErrors.RunStatusInvalid, again.Code);
        Assert.Equal(PayableErrors.SegregationOfDuties, self.Code);
        Assert.Equal("approved", approved.Status);
        Assert.Equal(("approved", null), (approved.Approval!.Decision, approved.Approval.Reason));
        Assert.Equal(2, authorized.Count);
        Assert.Equal("executed", executed.Status);
        Assert.NotNull(executed.ExecutedAt);
        Assert.Equal(2, paid.Count);
        Assert.Equal(PayableErrors.RunStatusInvalid, cancelAfter.Code);
        Assert.Equal((122m, 244m), (a.TotalPaid, b.TotalPaid));
        var payments = _harness.Repository<SupplierPayment>().Items;
        Assert.Equal(2, payments.Count);
        Assert.All(payments, p => Assert.Equal(SupplierPayment.PaymentType, p.Type));
        Assert.Equal(["paid"], _harness.Repository<PayablePaymentRunTransfer>().Items.Select(t => t.Status));
    }

    [Fact]
    public async Task Reject_FreesTheItems()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = Guid.Parse((await _harness.CreateBatchAsync()).Id);
        var draft = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new RejectPayableBatchCommand(id) { Reason = new Optional<string?>("Early") }));
        _ = await _harness.Send(new SubmitPayableBatchCommand(id));
        _harness.ActingUser = Guid.NewGuid();

        var rejected = await _harness.Send(new RejectPayableBatchCommand(id) { Reason = new Optional<string?>("Cash flow") });

        Assert.Equal(PayableErrors.RunStatusInvalid, draft.Code);
        Assert.Equal(("rejected", "rejected", "Cash flow"), (rejected.Status, rejected.Approval!.Decision, rejected.Approval.Reason));
        Assert.Equal("open", Assert.Single(await _harness.ItemsAsync()).Status);
        await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new CancelPayableBatchCommand(id)));
    }

    [Fact]
    public async Task Cancel_DropsADraftAndFreesTheItems()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = Guid.Parse((await _harness.CreateBatchAsync()).Id);

        var cancelled = await _harness.Send(new CancelPayableBatchCommand(id));
        await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new CancelPayableBatchCommand(id)));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new CancelPayableBatchCommand(Guid.NewGuid())));

        Assert.Equal("cancelled", cancelled.Status);
        Assert.Equal("open", Assert.Single(await _harness.ItemsAsync()).Status);
    }

    [Fact]
    public async Task Cancel_KeepsTheHoldOfAnItemBlockedMeanwhile()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = Guid.Parse((await _harness.CreateBatchAsync()).Id);
        var item = (await _harness.ItemsAsync()).Single().Id;
        _ = await _harness.Send(new BlockPayableItemCommand(item) { Kind = new Optional<string?>("block"), Reason = new Optional<string?>("Audit") });

        _ = await _harness.Send(new CancelPayableBatchCommand(id));

        var blocked = Assert.Single(_harness.Repository<PayableOpenItem>().Items);
        Assert.Equal((PayableItemStatuses.Blocked, PayableItemStatuses.Open), (blocked.Status, blocked.StatusBeforeHold));
    }

    [Fact]
    public async Task Execute_IsRefusedWhileAnItemIsHeld()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = await ApprovedRunAsync();
        var item = (await _harness.ItemsAsync()).Single().Id;
        _ = await _harness.Send(new BlockPayableItemCommand(item) { Kind = new Optional<string?>("dispute"), Reason = new Optional<string?>("Wrong price") });

        var refused = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new ExecutePayableBatchCommand(id)));
        _ = await _harness.Send(new ReleasePayableItemCommand(item) { Reason = new Optional<string?>("Settled") });
        var executed = await _harness.Send(new ExecutePayableBatchCommand(id));

        Assert.Equal(PayableErrors.RunContainsHeldItems, refused.Code);
        Assert.Equal("executed", executed.Status);
    }

    [Fact]
    public async Task Execute_IsRefusedForAnInvoiceThatIsNoLongerApproved()
    {
        var supplier = _harness.AddSupplier("Acme");
        var invoice = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = await ApprovedRunAsync();
        typeof(PassiveInvoice).GetField("<ApprovalStatus>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(invoice, PassiveInvoiceStatuses.ApprovalPending);

        var refused = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new ExecutePayableBatchCommand(id)));

        Assert.Equal(PayableErrors.RunContainsUnapprovedInvoices, refused.Code);
    }

    [Fact]
    public async Task Execute_IsRefusedWhenTheBalanceChangedAfterThePreparation()
    {
        var supplier = _harness.AddSupplier("Acme");
        var invoice = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = await ApprovedRunAsync();
        invoice.ApplyPaid(50m);

        var refused = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new ExecutePayableBatchCommand(id)));

        Assert.Equal(PayableErrors.RunItemChanged, refused.Code);
    }

    [Fact]
    public async Task Run_OffsetsACreditNoteAndSettlesBothSides()
    {
        var supplier = _harness.AddSupplier("Acme");
        var invoice = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var credit = _harness.AddInvoice(supplier.Id, "CN-1", 30m, documentType: "TD04");
        var creditId = (await _harness.ItemsAsync(PayablesHarness.ItemFilter(documentType: "credit_note"))).Single().Id;
        var invoiceId = (await _harness.ItemsAsync(PayablesHarness.ItemFilter(documentType: "xml_invoice"))).Single().Id;

        var batch = await _harness.CreateBatchAsync([invoiceId], [creditId]);
        var id = Guid.Parse(batch.Id);
        _ = await _harness.Send(new SubmitPayableBatchCommand(id));
        _harness.ActingUser = Guid.NewGuid();
        _ = await _harness.Send(new ApprovePayableBatchCommand(id));
        _ = await _harness.Send(new ExecutePayableBatchCommand(id));

        var setOff = Assert.Single(batch.SetOffs);
        Assert.Equal((creditId, 36.6m, 85.4m), (setOff.CreditNoteId, batch.Totals.SetOffAmount, batch.Totals.NetAmount));
        Assert.Equal(122m, invoice.TotalPaid);
        Assert.Equal(36.6m, credit.TotalPaid);
        var types = _harness.Repository<SupplierPayment>().Items.Select(p => p.Type).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal([SupplierPayment.CreditOffsetType, SupplierPayment.CreditUsedType, SupplierPayment.PaymentType], types);
    }

    [Fact]
    public async Task Run_TakesTheCashDiscount()
    {
        var supplier = _harness.AddSupplier("Acme");
        var invoice = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddAgreement(supplier.Id);

        var batch = await _harness.CreateBatchAsync(skonto: true);
        var id = Guid.Parse(batch.Id);
        _ = await _harness.Send(new SubmitPayableBatchCommand(id));
        _harness.ActingUser = Guid.NewGuid();
        _ = await _harness.Send(new ApprovePayableBatchCommand(id));
        _ = await _harness.Send(new ExecutePayableBatchCommand(id));

        Assert.Equal((2.44m, 119.56m), (batch.Totals.SkontoSavings, batch.Totals.NetAmount));
        Assert.Equal(122m, invoice.TotalPaid);
        var types = _harness.Repository<SupplierPayment>().Items.Select(p => p.Type).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal([SupplierPayment.CashDiscountType, SupplierPayment.PaymentType], types);
        Assert.Equal("paid", Assert.Single(await _harness.ItemsAsync(PayablesHarness.ItemFilter(status: "paid"))).Status);
    }

    private async Task<Guid> ApprovedRunAsync()
    {
        var id = Guid.Parse((await _harness.CreateBatchAsync()).Id);
        _ = await _harness.Send(new SubmitPayableBatchCommand(id));
        _harness.ActingUser = Guid.NewGuid();
        _ = await _harness.Send(new ApprovePayableBatchCommand(id));
        return id;
    }
}
