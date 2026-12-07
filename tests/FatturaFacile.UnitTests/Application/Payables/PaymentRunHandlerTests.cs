// <copyright file="PaymentRunHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class PaymentRunHandlerTests : IDisposable
{
    private readonly PayablesHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Preview_ReturnsThePlanWithoutSavingAnything()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 200m, due: "2027-05-01");

        var plan = await _harness.Send(new PreviewPaymentRunQuery(PayablesHarness.RunCriteria(cutoff: "2026-12-31")));

        var row = Assert.Single(plan.Items);
        Assert.Equal(("A-1", "invoice", "122.00", "122.00"), (row.DocumentNumber, row.Kind, row.OpenAmount, row.CashAmount));
        var transfer = Assert.Single(plan.Transfers);
        Assert.Equal(("CH9300762011623852957", "EUR", 1, "122.00"), (transfer.CreditorIban, transfer.Currency, transfer.ItemsCount, transfer.Amount));
        Assert.Equal(["A-1"], transfer.DocumentNumbers);
        Assert.Equal(("122.00", "0.00", "0.00", "122.00", 1, 1), (plan.Totals.DebitTotal, plan.Totals.CreditNettedTotal, plan.Totals.SkontoTotal, plan.Totals.NetTotal, plan.Totals.ItemsCount, plan.Totals.TransfersCount));
        Assert.Empty(plan.Offsets);
        Assert.Empty(_harness.Repository<PayablePaymentRun>().Items);
    }

    [Fact]
    public async Task Preview_TakesTheCashDiscountAndReportsTheInvoicesLeftOut()
    {
        var supplier = _harness.AddSupplier("Acme");
        var noIban = _harness.AddSupplier("No bank", iban: null);
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(noIban.Id, "N-1", 100m);
        _ = _harness.AddAgreement(supplier.Id);

        var plan = await _harness.Send(new PreviewPaymentRunQuery(PayablesHarness.RunCriteria(skonto: true)));

        var row = Assert.Single(plan.Items);
        Assert.Equal(("2.00", "2.44", "119.56"), (row.SkontoPercentage, row.SkontoAmount, row.CashAmount));
        Assert.NotNull(row.SkontoDeadline);
        var excluded = Assert.Single(plan.Excluded);
        Assert.Equal(("N-1", "missing_iban"), (excluded.DocumentNumber, excluded.Reason));
    }

    [Fact]
    public async Task Preview_OffsetsTheCreditNotesUnlessTheyAreNotNetted()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "CN-1", 30m, documentType: "TD04");

        var netted = await _harness.Send(new PreviewPaymentRunQuery(PayablesHarness.RunCriteria()));
        var separate = await _harness.Send(new PreviewPaymentRunQuery(PayablesHarness.RunCriteria(netCredits: false)));

        Assert.Equal(("36.60", "85.40"), (netted.Totals.CreditNettedTotal, netted.Totals.NetTotal));
        Assert.Equal(("0.00", "122.00"), (separate.Totals.CreditNettedTotal, separate.Totals.NetTotal));
        Assert.Empty(separate.Offsets);
        Assert.Single(netted.Offsets);
    }

    [Fact]
    public async Task Create_SavesTheRunWithItsOptionsAndReservesTheItems()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 200m);
        var bank = Guid.NewGuid();

        var run = await _harness.CreateRunAsync(PayablesHarness.RunCriteria(skonto: false, netCredits: false, suppliers: [supplier.Id], bankAccount: bank, notes: "  October run "));

        Assert.StartsWith("DP-20261201-", run.RunNumber, StringComparison.Ordinal);
        Assert.Equal(("draft", "EUR", bank, false, false, "October run"), (run.Status, run.Currency, run.BankAccountId, run.IncludeSkonto, run.NetCreditNotes, run.Notes));
        Assert.Equal(("366.00", 2, 1), (run.Totals.NetTotal, run.Totals.ItemsCount, run.Totals.TransfersCount));
        Assert.Equal(2, run.Items!.Count);
        Assert.All(run.Items, row => Assert.Equal(("in_proposal", "invoice"), (row.ItemStatus, row.Kind)));
        var transfer = Assert.Single(run.Transfers!);
        Assert.Equal(("pending", 2, "366.00"), (transfer.Status, transfer.ItemsCount, transfer.Amount));
        Assert.Empty(run.Offsets!);
        Assert.Empty(run.Excluded);
        Assert.Null(run.Workflow.SubmittedBy);
        Assert.All(_harness.Repository<PayableOpenItem>().Items, i => Assert.Equal(PayableItemStatuses.InProposal, i.Status));
        Assert.Equal([supplier.Id.ToString("D")], System.Text.Json.JsonSerializer.Deserialize<string[]>(_harness.Repository<PayablePaymentRun>().Items.Single().SupplierIds!)!);
    }

    [Fact]
    public async Task Create_WithTickedItemsAndCreditNotes_UsesOnlyThose()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 200m, due: "2031-01-01");
        _ = _harness.AddInvoice(supplier.Id, "CN-1", 30m, documentType: "TD04");
        var ids = (await _harness.ItemsAsync()).ToDictionary(i => i.DocumentNumber, i => i.Id, StringComparer.Ordinal);

        var run = await _harness.CreateRunAsync(PayablesHarness.RunCriteria(itemIds: [ids["A-2"]], setOffIds: []));

        Assert.Equal("A-2", Assert.Single(run.Items!).DocumentNumber);
        Assert.Empty(run.Offsets!);
        Assert.Equal("open", (await _harness.ItemsAsync(PayablesHarness.ItemFilter(search: "CN-1"))).Single().Status);
    }

    [Fact]
    public async Task Create_WithoutAMatchingItem_Fails()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);

        var failure = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.CreateRunAsync(PayablesHarness.RunCriteria(cutoff: "2020-01-01")));

        Assert.Equal(PayableErrors.NoItemsMatch, failure.Code);
        Assert.Empty(_harness.Repository<PayablePaymentRun>().Items);
    }

    [Fact]
    public async Task Show_ReturnsTheRowsTheTransfersAndTheOffsets()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "CN-1", 30m, documentType: "TD04");
        var created = await _harness.CreateRunAsync();

        var shown = await _harness.Send(new GetPaymentRunQuery(created.Id));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetPaymentRunQuery(Guid.NewGuid())));

        Assert.Equal((created.Id, created.RunNumber), (shown.Id, shown.RunNumber));
        Assert.Equal(["A-1", "CN-1"], shown.Items!.Select(i => i.DocumentNumber).Order(StringComparer.Ordinal));
        var credit = shown.Items!.Single(i => string.Equals(i.Kind, "credit_note", StringComparison.Ordinal));
        Assert.Equal("36.60", credit.CreditUsedAmount);
        var offset = Assert.Single(shown.Offsets!);
        Assert.Equal("36.60", offset.Amount);
        Assert.Equal("85.40", Assert.Single(shown.Transfers!).Amount);
        Assert.Equal(PayableErrors.PaymentRunNotFound, missing.Code);
    }

    [Fact]
    public async Task List_FiltersBySupplierAndStatusAndLeavesTheRowsOut()
    {
        var acme = _harness.AddSupplier("Acme");
        var other = _harness.AddSupplier("Other", iban: "CH5604835012345678009");
        _ = _harness.AddInvoice(acme.Id, "A-1", 100m);
        _ = _harness.AddInvoice(other.Id, "B-1", 100m);
        var first = await _harness.CreateRunAsync(PayablesHarness.RunCriteria(suppliers: [acme.Id]));
        var second = await _harness.CreateRunAsync(PayablesHarness.RunCriteria(suppliers: [other.Id]));
        _ = await _harness.Send(new SubmitPaymentRunCommand(second.Id));

        var all = await _harness.Send(new ListPaymentRunsQuery(GridRequest.Default, new PaymentRunsFilter(null, null, null, null)));
        var ofAcme = await _harness.Send(new ListPaymentRunsQuery(GridRequest.Default, new PaymentRunsFilter(null, acme.Id.ToString("D"), null, null)));
        var pending = await _harness.Send(new ListPaymentRunsQuery(GridRequest.Default, new PaymentRunsFilter("pending_cfo_approval", null, null, null)));
        var paged = await _harness.Send(new ListPaymentRunsQuery(new GridRequest(page: 2, perPage: 1), new PaymentRunsFilter(null, null, null, null)));

        Assert.Equal(2, all.Page!.Items.Count);
        Assert.All(all.Page.Items, run => Assert.Null(run.Items));
        Assert.Equal(first.Id, Assert.Single(ofAcme.Page!.Items).Id);
        Assert.Equal(second.Id, Assert.Single(pending.Page!.Items).Id);
        Assert.Equal((2, 2), (paged.Page!.CurrentPage, paged.Page.Total));
        Assert.Single(paged.Page.Items);
    }

    [Fact]
    public async Task Run_GoesThroughSubmitRecallApproveAndExecute()
    {
        var supplier = _harness.AddSupplier("Acme");
        var invoice = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var preparer = _harness.ActingUser;
        var cfo = Guid.NewGuid();
        var run = await _harness.CreateRunAsync();

        var early = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new ExecutePaymentRunCommand(run.Id)));
        var notPending = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new RecallPaymentRunCommand(run.Id)));
        var submitted = await _harness.Send(new SubmitPaymentRunCommand(run.Id));
        var recalled = await _harness.Send(new RecallPaymentRunCommand(run.Id));
        _ = await _harness.Send(new SubmitPaymentRunCommand(run.Id));
        var self = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new ApprovePaymentRunCommand(run.Id)));
        _harness.ActingUser = cfo;
        var approved = await _harness.Send(new ApprovePaymentRunCommand(run.Id));
        _harness.ActingUser = preparer;
        var executed = await _harness.Send(new ExecutePaymentRunCommand(run.Id));

        Assert.Equal(PayableErrors.RunNotAuthorized, early.Code);
        Assert.Equal(PayableErrors.RunStatusInvalid, notPending.Code);
        Assert.Equal(("pending_cfo_approval", preparer), (submitted.Status, submitted.Workflow.SubmittedBy));
        Assert.NotNull(submitted.Workflow.SubmittedAt);
        Assert.Equal(("draft", null, null), (recalled.Status, recalled.Workflow.SubmittedBy, recalled.Workflow.SubmittedAt));
        Assert.Equal(PayableErrors.SegregationOfDuties, self.Code);
        Assert.Equal(("authorized", cfo), (approved.Status, approved.Workflow.ApprovedBy));
        Assert.All(approved.Items!, row => Assert.Equal("authorized", row.ItemStatus));
        Assert.Equal(("executed", preparer), (executed.Status, executed.Workflow.ExecutedBy));
        Assert.NotNull(executed.Workflow.ExecutedAt);
        Assert.All(executed.Items!, row => Assert.Equal("paid", row.ItemStatus));
        Assert.Equal("paid", Assert.Single(executed.Transfers!).Status);
        Assert.Equal(122m, invoice.TotalPaid);
        Assert.Equal(SupplierPayment.PaymentType, Assert.Single(_harness.Repository<SupplierPayment>().Items).Type);
    }

    [Fact]
    public async Task Approve_AndReject_NeedAnIdentifiedUser()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var run = await _harness.CreateRunAsync();
        _ = await _harness.Send(new SubmitPaymentRunCommand(run.Id));
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new ApprovePaymentRunCommand(run.Id)));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new RejectPaymentRunCommand(run.Id) { Reason = new Optional<string?>("No funds") }));
    }

    [Fact]
    public async Task Reject_FreesTheItemsAndKeepsTheReason()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var run = await _harness.CreateRunAsync();
        var draft = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new RejectPaymentRunCommand(run.Id) { Reason = new Optional<string?>("Early") }));
        _ = await _harness.Send(new SubmitPaymentRunCommand(run.Id));
        var cfo = Guid.NewGuid();
        _harness.ActingUser = cfo;

        var rejected = await _harness.Send(new RejectPaymentRunCommand(run.Id) { Reason = new Optional<string?>("Cash flow") });

        Assert.Equal(PayableErrors.RunStatusInvalid, draft.Code);
        Assert.Equal(("rejected", cfo, "Cash flow"), (rejected.Status, rejected.Workflow.RejectedBy, rejected.Workflow.RejectionReason));
        Assert.NotNull(rejected.Workflow.RejectedAt);
        Assert.Equal("open", Assert.Single(await _harness.ItemsAsync()).Status);
        var freed = Assert.Single(_harness.Repository<PayableOpenItemEvent>().Items, e => string.Equals(e.EventName, PayableOpenItemEvent.RunRejected, StringComparison.Ordinal));
        Assert.Equal("Cash flow", freed.Reason);
    }

    [Fact]
    public async Task Cancel_DropsARunAndAppendsTheReasonToTheNotes()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 100m);
        var withNotes = await _harness.CreateRunAsync(PayablesHarness.RunCriteria(itemIds: [(await _harness.ItemsAsync(PayablesHarness.ItemFilter(search: "A-1"))).Single().Id], notes: "Initial"));
        var plain = await _harness.CreateRunAsync();

        var cancelled = await _harness.Send(new CancelPaymentRunCommand(withNotes.Id) { Reason = new Optional<string?>("Wrong bank") });
        var silent = await _harness.Send(new CancelPaymentRunCommand(plain.Id));
        var again = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new CancelPaymentRunCommand(plain.Id)));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new CancelPaymentRunCommand(Guid.NewGuid())));

        Assert.Equal(("cancelled", "Initial\nWrong bank"), (cancelled.Status, cancelled.Notes));
        Assert.Equal(("cancelled", null), (silent.Status, silent.Notes));
        Assert.Equal(PayableErrors.RunStatusInvalid, again.Code);
        Assert.Equal(PayableErrors.PaymentRunNotFound, missing.Code);
        Assert.All(await _harness.ItemsAsync(), i => Assert.Equal("open", i.Status));
        Assert.Contains(_harness.Repository<PayableOpenItemEvent>().Items, e => string.Equals(e.EventName, PayableOpenItemEvent.RunCancelled, StringComparison.Ordinal) && string.Equals(e.Reason, "Wrong bank", StringComparison.Ordinal));
    }

    [Fact]
    public async Task RemoveItem_WorksTheDraftOutAgain()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 200m);
        var ids = (await _harness.ItemsAsync()).ToDictionary(i => i.DocumentNumber, i => i.Id, StringComparer.Ordinal);
        var run = await _harness.CreateRunAsync();

        var changed = await _harness.Send(new RemovePaymentRunItemCommand(run.Id, ids["A-1"]));

        Assert.Equal(("draft", "244.00", 1, 1), (changed.Status, changed.Totals.NetTotal, changed.Totals.ItemsCount, changed.Totals.TransfersCount));
        Assert.Equal("A-2", Assert.Single(changed.Items!).DocumentNumber);
        Assert.Equal("244.00", Assert.Single(changed.Transfers!).Amount);
        var statuses = (await _harness.ItemsAsync()).ToDictionary(i => i.DocumentNumber, i => i.Status, StringComparer.Ordinal);
        Assert.Equal(("open", "in_batch"), (statuses["A-1"], statuses["A-2"]));
        Assert.Contains(_harness.Repository<PayableOpenItemEvent>().Items, e => string.Equals(e.EventName, PayableOpenItemEvent.RunItemRemoved, StringComparison.Ordinal) && e.OpenItemId == ids["A-1"]);
        Assert.Single(_harness.Repository<PayablePaymentRunItem>().Items);
    }

    [Fact]
    public async Task RemoveItem_ThatMovesTheCreditNoteToTheRemainingInvoice()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 200m);
        _ = _harness.AddInvoice(supplier.Id, "CN-1", 30m, documentType: "TD04");
        var ids = (await _harness.ItemsAsync()).ToDictionary(i => i.DocumentNumber, i => i.Id, StringComparer.Ordinal);
        var run = await _harness.CreateRunAsync();

        var changed = await _harness.Send(new RemovePaymentRunItemCommand(run.Id, ids["A-1"]));

        var offset = Assert.Single(changed.Offsets!);
        Assert.Equal((ids["A-2"], ids["CN-1"], "36.60"), (offset.DebitItemId, offset.CreditItemId, offset.Amount));
        Assert.Equal(("244.00", "36.60", "207.40", changed.Items!.Count), (changed.Totals.DebitTotal, changed.Totals.CreditNettedTotal, changed.Totals.NetTotal, changed.Totals.ItemsCount));
    }

    [Fact]
    public async Task RemoveItem_OfTheLastInvoice_CancelsTheRun()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = (await _harness.ItemsAsync()).Single().Id;
        var run = await _harness.CreateRunAsync();

        var changed = await _harness.Send(new RemovePaymentRunItemCommand(run.Id, id));

        Assert.Equal(("cancelled", "0.00", 0, 0), (changed.Status, changed.Totals.NetTotal, changed.Totals.ItemsCount, changed.Totals.TransfersCount));
        Assert.Empty(changed.Items!);
        Assert.Equal("open", (await _harness.ItemsAsync()).Single().Status);
    }

    [Fact]
    public async Task RemoveItem_ReportsTheHeldInvoicesThatRemain()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-3", 100m);
        var ids = (await _harness.ItemsAsync()).ToDictionary(i => i.DocumentNumber, i => i.Id, StringComparer.Ordinal);
        var run = await _harness.CreateRunAsync();
        _ = await _harness.Send(new BlockPayableItemCommand(ids["A-2"]) { Kind = new Optional<string?>("block"), Reason = new Optional<string?>("Audit") });

        var changed = await _harness.Send(new RemovePaymentRunItemCommand(run.Id, ids["A-1"]));

        Assert.Equal("A-3", Assert.Single(changed.Items!).DocumentNumber);
        var excluded = Assert.Single(changed.Excluded);
        Assert.Equal(("A-2", "administrative_block", ids["A-2"]), (excluded.DocumentNumber, excluded.Reason, excluded.OpenItemId));
        Assert.Equal(supplier.Id, excluded.SupplierId);
    }

    [Fact]
    public async Task RemoveItem_LeavingOnlyAHeldInvoice_CancelsTheRunAndKeepsTheExclusion()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 100m);
        var ids = (await _harness.ItemsAsync()).ToDictionary(i => i.DocumentNumber, i => i.Id, StringComparer.Ordinal);
        var run = await _harness.CreateRunAsync();
        _ = await _harness.Send(new BlockPayableItemCommand(ids["A-2"]) { Kind = new Optional<string?>("dispute"), Reason = new Optional<string?>("Wrong price") });

        var changed = await _harness.Send(new RemovePaymentRunItemCommand(run.Id, ids["A-1"]));

        Assert.Equal(("cancelled", 0), (changed.Status, changed.Totals.ItemsCount));
        Assert.Equal("disputed", Assert.Single(changed.Excluded).Reason);
    }

    [Fact]
    public async Task RemoveItem_RefusesWhatIsNotRemovable()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "CN-1", 30m, documentType: "TD04");
        var ids = (await _harness.ItemsAsync()).ToDictionary(i => i.DocumentNumber, i => i.Id, StringComparer.Ordinal);
        var run = await _harness.CreateRunAsync();

        var credit = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new RemovePaymentRunItemCommand(run.Id, ids["CN-1"])));
        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new RemovePaymentRunItemCommand(run.Id, Guid.NewGuid())));
        var missingRun = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new RemovePaymentRunItemCommand(Guid.NewGuid(), ids["A-1"])));
        _ = await _harness.Send(new SubmitPaymentRunCommand(run.Id));
        var submitted = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new RemovePaymentRunItemCommand(run.Id, ids["A-1"])));

        Assert.Equal(PayableErrors.CreditNoteRowNotRemovable, credit.Code);
        Assert.Equal(PayableErrors.RunItemNotFound, unknown.Code);
        Assert.Equal(PayableErrors.PaymentRunNotFound, missingRun.Code);
        Assert.Equal(PayableErrors.RunStatusInvalid, submitted.Code);
    }

    [Fact]
    public void Handlers_RejectANullRequest()
    {
        Rejects(() => _harness.Service<PreviewPaymentRunQueryHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<CreatePaymentRunCommandHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<GetPaymentRunQueryHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<ListPaymentRunsQueryHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<SubmitPaymentRunCommandHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<RecallPaymentRunCommandHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<ApprovePaymentRunCommandHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<RejectPaymentRunCommandHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<ExecutePaymentRunCommandHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<CancelPaymentRunCommandHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<RemovePaymentRunItemCommandHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<PaymentRunPresenter>().ToDtoAsync(null!, CancellationToken.None));
        Rejects(() => _harness.Service<PaymentRunPlanCleaner>().ClearAsync(null!, [], CancellationToken.None));
        Rejects(() => _harness.Service<PaymentRunPlanCleaner>().ClearAsync(new PayablePaymentRun("DP-1", "EUR", new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 1)), null!, CancellationToken.None));
        Rejects(() => _harness.Service<PayableBatchPlanner>().PlanSelectedAsync(null!, [], [], Criteria(), CancellationToken.None));
        Rejects(() => _harness.Service<PayableBatchPlanner>().PlanSelectedAsync([], null!, [], Criteria(), CancellationToken.None));
        Rejects(() => _harness.Service<PayableBatchPlanner>().PlanSelectedAsync([], [], null!, Criteria(), CancellationToken.None));
        Rejects(() => _harness.Service<PayableBatchPlanner>().PlanSelectedAsync([], [], [], null!, CancellationToken.None));
        Rejects(() => _harness.Service<PaymentRunLifecycle>().ReleaseItemsAsync(null!, "x", actorId: null, reason: null, CancellationToken.None));
        Rejects(() => _harness.Service<PaymentRunWriter>().StoreAsync(null!, new PaymentRunPlan([], [], [], [], new PlanTotals(0m, 0m, 0m, 0m, 0, 0)), actorId: null, CancellationToken.None));
        Rejects(() => _harness.Service<PaymentRunWriter>().StoreAsync(new PayablePaymentRun("DP-1", "EUR", new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 1)), null!, actorId: null, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => PaymentRunPresenter.Plan(null!));
        Assert.Throws<ArgumentNullException>(() => PaymentRunPresenter.ToSummary(null!));
        Assert.Throws<ArgumentNullException>(() => PaymentRunWriter.ExcludedJson(null!));
    }

    [Fact]
    public void Writer_StoresAnEmptyExclusionListAsNothing()
    {
        Assert.Null(PaymentRunWriter.ExcludedJson([]));
        Assert.Contains("\"reason\":\"disputed\"", PaymentRunWriter.ExcludedJson([new PlannedExclusion(Guid.NewGuid(), "A-1", Guid.NewGuid(), "disputed")]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Execute_BooksWhatTheRunSettledInTheLedger()
    {
        var supplier = _harness.AddSupplier("Acme");
        var invoice = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var posted = Guid.NewGuid();
        invoice.LinkJournalEntry(posted);
        IReadOnlyList<SettledPayable>? settled = null;
        _harness.Journal
            .Setup(j => j.PostAsync(It.IsAny<PayablePaymentRun>(), It.IsAny<IReadOnlyList<SettledPayable>>(), It.IsAny<CancellationToken>()))
            .Callback((PayablePaymentRun _, IReadOnlyList<SettledPayable> rows, CancellationToken _) => settled = rows)
            .ReturnsAsync((Guid?)null);
        var run = await _harness.CreateRunAsync();
        _ = await _harness.Send(new SubmitPaymentRunCommand(run.Id));
        _harness.ActingUser = Guid.NewGuid();
        _ = await _harness.Send(new ApprovePaymentRunCommand(run.Id));

        _ = await _harness.Send(new ExecutePaymentRunCommand(run.Id));

        var row = Assert.Single(settled!);
        Assert.Equal((supplier.Id, (Guid?)posted, 100m), (row.SupplierId, row.InvoiceJournalEntryId, row.Cash + row.Skonto));
    }

    private static PayableBatchCriteria Criteria() => new("EUR", new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 1), IncludeSkonto: true, SupplierIds: null, ItemIds: null, SetOffIds: null);

    private static void Rejects(Func<Task> call)
    {
        void Invoke() => _ = call();
        Assert.Throws<ArgumentNullException>(Invoke);
    }

    private static void Rejects<T>(Func<Task<T>> call)
    {
        void Invoke() => _ = call();
        Assert.Throws<ArgumentNullException>(Invoke);
    }
}
