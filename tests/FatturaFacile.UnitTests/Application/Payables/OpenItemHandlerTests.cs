// <copyright file="OpenItemHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using System.Text.Json;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class OpenItemHandlerTests : IDisposable
{
    private readonly PayablesHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task List_DrawsTheLaravelResourceAndSyncsTheInvoices()
    {
        var supplier = _harness.AddSupplier("Acme Supplies");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "CN-1", 10m, documentType: "TD04");

        var items = await ListAsync();

        Assert.Equal(["A-1", "CN-1"], items.Select(i => i.DocumentNumber));
        var invoice = items[0];
        Assert.Equal((supplier.Id, "Acme Supplies", "invoice", "electronic_xml", "open"), (invoice.SupplierId, invoice.SupplierName, invoice.Kind, invoice.Source, invoice.Status));
        Assert.Equal(("122.00", "0.00", "0.00", "122.00", "EUR"), (invoice.OriginalAmount, invoice.PaidAmount, invoice.DiscountTakenAmount, invoice.OpenAmount, invoice.Currency));
        Assert.Equal((new DateOnly(2026, 3, 5), new DateOnly(2026, 4, 5)), (invoice.DocumentDate, invoice.DueDate));
        Assert.Equal(new DateOnly(2026, 12, 1).DayNumber - new DateOnly(2026, 4, 5).DayNumber, invoice.DaysPastDue);
        Assert.NotNull(invoice.PassiveInvoiceId);
        Assert.Equal("CH9300762011623852957", invoice.CreditorIban);
        Assert.Null(invoice.Hold);
        Assert.Null(invoice.PaymentBlock);
        Assert.Null(invoice.PaymentRunId);
        Assert.False(invoice.SkontoEligible);
        Assert.Null(invoice.SkontoPercentage);
        Assert.Null(invoice.SkontoDeadlineDate);
        Assert.Null(invoice.SkontoDaysRemaining);
        Assert.Equal(("0.00", "122.00", "122.00"), (invoice.SkontoSavingsAmount, invoice.NetPayableWithSkonto, invoice.StandardAmount));
        Assert.Null(invoice.SkontoTermsSource);
        Assert.Null(invoice.SkontoNetDays);
        Assert.Equal("credit_note", items[1].Kind);
    }

    [Fact]
    public async Task List_AppliesTheFilters()
    {
        var one = _harness.AddSupplier("One");
        var two = _harness.AddSupplier("Two");
        _ = _harness.AddInvoice(one.Id, "A-1", 100m, due: "2026-04-05");
        _ = _harness.AddInvoice(two.Id, "B-1", 100m, due: "2026-09-05");
        _ = _harness.AddInvoice(two.Id, "CN-1", 10m, due: "2026-09-05", documentType: "TD04");

        Assert.Equal(3, (await ListAsync()).Count);
        Assert.Equal(["B-1", "CN-1"], (await ListAsync(Filter() with { SupplierId = two.Id.ToString("D") })).Select(i => i.DocumentNumber).Order(StringComparer.Ordinal));
        Assert.Equal(3, (await ListAsync(Filter() with { Status = "open", Currency = "eur", OnlyPayable = "true" })).Count);
        Assert.Empty(await ListAsync(Filter() with { Status = "in_proposal" }));
        Assert.Equal("CN-1", Assert.Single(await ListAsync(Filter() with { Kind = "credit_note" })).DocumentNumber);
        Assert.Equal(2, (await ListAsync(Filter() with { Kind = "invoice" })).Count);
        Assert.Equal("A-1", Assert.Single(await ListAsync(Filter() with { DueTo = "2026-05-01" })).DocumentNumber);
        Assert.Equal(2, (await ListAsync(Filter() with { DueFrom = "2026-06-01" })).Count);
        Assert.Equal("A-1", Assert.Single(await ListAsync(Filter() with { Search = "a-1" })).DocumentNumber);
        Assert.Empty(await ListAsync(Filter() with { Currency = "CHF" }));
        Assert.Equal(3, (await ListAsync(Filter() with { OnlyPayable = "false", SkontoEligible = "false" })).Count);
    }

    [Fact]
    public async Task List_WithOnlyPayable_LeavesOutTheHeldAndSettledItems()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 100m);
        var settledInvoice = _harness.AddInvoice(supplier.Id, "A-3", 100m);
        var ids = (await ListAsync()).ToDictionary(i => i.DocumentNumber, i => i.Id, StringComparer.Ordinal);
        _ = await _harness.Send(new HoldOpenItemCommand(ids["A-2"], Dispute: true) { Reason = new Optional<string?>("Wrong price") });
        settledInvoice.ApplyPaid(122m);
        var settled = await _harness.Send(new GetOpenItemQuery(ids["A-3"], null));

        var payable = await ListAsync(Filter() with { OnlyPayable = "1" });
        var paid = await ListAsync(Filter() with { Status = "paid" });

        Assert.Equal(("paid", "settled"), (settled.Status, settled.PaymentBlock));
        Assert.Equal("A-1", Assert.Single(payable).DocumentNumber);
        Assert.Equal("A-3", Assert.Single(paid).DocumentNumber);
    }

    [Fact]
    public async Task List_WithSkontoEligible_KeepsTheItemsThatStillEarnTheDiscountAtTheAsOfDate()
    {
        var supplier = _harness.AddSupplier("Acme");
        var other = _harness.AddSupplier("Other");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(other.Id, "B-1", 100m);
        _ = _harness.AddAgreement(supplier.Id, 2m, 60);

        var early = await ListAsync(Filter() with { SkontoEligible = "true", AsOf = "2026-04-01" });
        var late = await ListAsync(Filter() with { SkontoEligible = "true" });

        var item = Assert.Single(early);
        Assert.Equal("A-1", item.DocumentNumber);
        Assert.True(item.SkontoEligible);
        Assert.Equal(("2.00", "2.44", "119.56", "supplier_agreement"), (item.SkontoPercentage, item.SkontoSavingsAmount, item.NetPayableWithSkonto, item.SkontoTermsSource));
        Assert.Equal(new DateOnly(2026, 5, 4), item.SkontoDeadlineDate);
        Assert.Equal(33, item.SkontoDaysRemaining);
        Assert.Empty(late);
    }

    [Fact]
    public async Task List_FlagsTheItemsThatCannotBePaid()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "OPEN", 100m);
        _ = _harness.AddInvoice(supplier.Id, "BLOCKED", 100m);
        var unapproved = _harness.AddInvoice(supplier.Id, "UNAPPROVED", 100m);
        typeof(PassiveInvoice).GetField("<ApprovalStatus>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(unapproved, PassiveInvoiceStatuses.ApprovalPending);
        var blocked = (await ListAsync()).Single(i => string.Equals(i.DocumentNumber, "BLOCKED", StringComparison.Ordinal));
        _ = await _harness.Send(new HoldOpenItemCommand(blocked.Id, Dispute: false) { Reason = new Optional<string?>("Missing documents") });

        var items = (await ListAsync()).ToDictionary(i => i.DocumentNumber, StringComparer.Ordinal);

        Assert.Null(items["OPEN"].PaymentBlock);
        Assert.Equal("administrative_block", items["BLOCKED"].PaymentBlock);
        Assert.Equal("invoice_not_approved", items["UNAPPROVED"].PaymentBlock);
    }

    [Fact]
    public async Task List_ShowsTheRunThatReservesAnItem()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var batch = await _harness.CreateBatchAsync();

        var item = Assert.Single(await ListAsync());

        Assert.Equal(("in_proposal", "in_payment_run", Guid.Parse(batch.Id)), (item.Status, item.PaymentBlock, item.PaymentRunId));
    }

    [Fact]
    public async Task List_PagesTheResult()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m, due: "2026-04-05");
        _ = _harness.AddInvoice(supplier.Id, "A-2", 100m, due: "2026-05-05");
        _ = _harness.AddInvoice(supplier.Id, "A-3", 100m, due: "2026-06-05");

        var result = await _harness.Send(new ListOpenItemsQuery(new GridRequest(page: 2, perPage: 2), Filter()));

        var page = result.Page!;
        Assert.Equal(("A-3", 3, 2), (Assert.Single(page.Items).DocumentNumber, page.Total, page.CurrentPage));
    }

    [Fact]
    public async Task Show_ReturnsTheItemAtTheAsOfDateOrFailsWith404()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddAgreement(supplier.Id, 2m, 60);
        var id = (await ListAsync()).Single().Id;

        var today = await _harness.Send(new GetOpenItemQuery(id, null));
        var early = await _harness.Send(new GetOpenItemQuery(id, "2026-04-01"));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetOpenItemQuery(Guid.NewGuid(), null)));

        Assert.Equal(id, today.Id);
        Assert.False(today.SkontoEligible);
        Assert.True(early.SkontoEligible);
        Assert.Equal(PayableErrors.OpenItemNotFound, missing.Code);
    }

    [Fact]
    public async Task Create_RegistersAManualItemAndLogsIt()
    {
        var supplier = _harness.AddSupplier("Acme");

        var created = await _harness.Send(Create(supplier.Id));
        var history = await _harness.Send(new GetOpenItemHistoryQuery(created.Id));

        Assert.Equal(("manual", "invoice", "M-1", "EUR", "open"), (created.Source, created.Kind, created.DocumentNumber, created.Currency, created.Status));
        Assert.Equal(("100.50", "100.50", "0.00"), (created.OriginalAmount, created.OpenAmount, created.PaidAmount));
        Assert.Equal("CH9300762011623852957", created.CreditorIban);
        Assert.Equal("Rent", created.Notes);
        Assert.Null(created.PassiveInvoiceId);
        Assert.Equal(("Acme", true), (created.SupplierName, created.SkontoEligible));
        Assert.Equal("2.00", created.SkontoPercentage);
        var entry = Assert.Single(history);
        Assert.Equal(("created", null, "open"), (entry.Event, entry.FromStatus, entry.ToStatus));
        Assert.Equal("manual", entry.Context!.Value.GetProperty("source").GetString());
    }

    [Fact]
    public async Task Create_DefaultsTheKindAndKeepsOptionalFieldsEmpty()
    {
        var supplier = _harness.AddSupplier("Acme");
        var command = Create(supplier.Id) with
        {
            Kind = default,
            CreditorIban = default,
            SkontoPercentage = default,
            SkontoDays = default,
            Notes = default,
        };

        var created = await _harness.Send(command);
        var credit = await _harness.Send(Create(supplier.Id) with { Kind = new Optional<string?>("credit_note"), DocumentNumber = new Optional<string?>("CN-9") });

        Assert.Equal(("invoice", null, null, false), (created.Kind, created.CreditorIban, created.Notes, created.SkontoEligible));
        Assert.Equal("credit_note", credit.Kind);
    }

    [Fact]
    public async Task Hold_PutsTheItemOnHoldAndRefusesWhatCannotBeHeld()
    {
        var supplier = _harness.AddSupplier("Acme");
        var invoice = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = (await ListAsync()).Single().Id;

        var disputed = await _harness.Send(new HoldOpenItemCommand(id, Dispute: true) { Reason = new Optional<string?>("Wrong price") });
        var again = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new HoldOpenItemCommand(id, Dispute: false) { Reason = new Optional<string?>("Again") }));
        _ = await _harness.Send(new ReleaseOpenItemCommand(id) { Reason = new Optional<string?>("Credit note received") });
        var blocked = await _harness.Send(new HoldOpenItemCommand(id, Dispute: false) { Reason = new Optional<string?>("Audit") });
        _ = await _harness.Send(new ReleaseOpenItemCommand(id) { Reason = new Optional<string?>("Audited") });
        invoice.ApplyPaid(122m);
        var settled = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new HoldOpenItemCommand(id, Dispute: true) { Reason = new Optional<string?>("Late") }));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new HoldOpenItemCommand(Guid.NewGuid(), Dispute: true) { Reason = new Optional<string?>("Late") }));

        Assert.Equal(("disputed", "dispute", "Wrong price", "disputed"), (disputed.Status, disputed.Hold!.Type, disputed.Hold.Reason, disputed.PaymentBlock));
        Assert.NotNull(disputed.Hold.HeldAt);
        Assert.NotNull(disputed.Hold.HeldBy);
        Assert.Equal(PayableErrors.OpenItemAlreadyHeld, again.Code);
        Assert.Equal(("blocked", "administrative_block", "administrative_block"), (blocked.Status, blocked.Hold!.Type, blocked.PaymentBlock));
        Assert.Equal(PayableErrors.OpenItemSettled, settled.Code);
        Assert.Equal(PayableErrors.OpenItemNotFound, missing.Code);
    }

    [Fact]
    public async Task Release_LiftsTheHoldAndKeepsTheHistory()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = (await ListAsync()).Single().Id;
        var notHeld = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new ReleaseOpenItemCommand(id) { Reason = new Optional<string?>("Nothing") }));
        _ = await _harness.Send(new HoldOpenItemCommand(id, Dispute: true) { Reason = new Optional<string?>("Wrong price") });

        var released = await _harness.Send(new ReleaseOpenItemCommand(id) { Reason = new Optional<string?>("Credit note received") });
        var history = await _harness.Send(new GetOpenItemHistoryQuery(id));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ReleaseOpenItemCommand(Guid.NewGuid()) { Reason = new Optional<string?>("Nothing") }));

        Assert.Equal(PayableErrors.OpenItemNotHeld, notHeld.Code);
        Assert.Equal(("open", null), (released.Status, released.Hold));
        Assert.Equal(["disputed", "released"], history.Select(h => h.Event));
        Assert.Equal(("disputed", "open", "Credit note received"), (history[1].FromStatus, history[1].ToStatus, history[1].Reason));
        Assert.Equal("dispute", history[1].Context!.Value.GetProperty("held_reason").GetString());
        Assert.Equal(PayableErrors.OpenItemNotFound, missing.Code);
    }

    [Fact]
    public async Task Release_OfAnItemReservedByARun_GoesBackToTheRun()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var batch = await _harness.CreateBatchAsync();
        var id = (await ListAsync()).Single().Id;
        _ = await _harness.Send(new HoldOpenItemCommand(id, Dispute: false) { Reason = new Optional<string?>("Check") });

        var released = await _harness.Send(new ReleaseOpenItemCommand(id) { Reason = new Optional<string?>("Checked") });

        Assert.Equal(("in_proposal", Guid.Parse(batch.Id)), (released.Status, released.PaymentRunId));
    }

    [Fact]
    public async Task SkontoTerms_SetsAndClearsTheDocumentOverride()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = (await ListAsync()).Single().Id;

        var set = await _harness.Send(new SetOpenItemSkontoTermsCommand(id) { SkontoPercentage = new Optional<decimal?>(2.509m), SkontoDays = new Optional<int?>(36500) });
        var cleared = await _harness.Send(new SetOpenItemSkontoTermsCommand(id) { SkontoPercentage = new Optional<decimal?>(null), SkontoDays = new Optional<int?>(null) });
        var history = await _harness.Send(new GetOpenItemHistoryQuery(id));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new SetOpenItemSkontoTermsCommand(Guid.NewGuid()) { SkontoPercentage = new Optional<decimal?>(null), SkontoDays = new Optional<int?>(null) }));

        Assert.Equal((true, "2.50", "document"), (set.SkontoEligible, set.SkontoPercentage, set.SkontoTermsSource));
        Assert.Equal((false, null), (cleared.SkontoEligible, cleared.SkontoPercentage));
        Assert.Equal(["skonto_terms_changed", "skonto_terms_changed"], history.Select(h => h.Event));
        Assert.Equal(("open", "open"), (history[0].FromStatus, history[0].ToStatus));
        Assert.Equal("2.50", history[0].Context!.Value.GetProperty("skonto_percentage").GetString());
        Assert.Equal(JsonValueKind.Null, history[1].Context!.Value.GetProperty("skonto_percentage").ValueKind);
        Assert.Equal(PayableErrors.OpenItemNotFound, missing.Code);
    }

    [Fact]
    public async Task History_ListsTheEntriesOldestFirstAndFailsFor404()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var batch = await _harness.CreateBatchAsync();
        var id = (await ListAsync()).Single().Id;
        _ = await _harness.Send(new CancelPayableBatchCommand(Guid.Parse(batch.Id)));

        var history = await _harness.Send(new GetOpenItemHistoryQuery(id));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetOpenItemHistoryQuery(Guid.NewGuid())));

        Assert.Equal("proposed", history[0].Event);
        Assert.Equal(history.OrderBy(h => h.OccurredAt, StringComparer.Ordinal).Select(h => h.Id), history.Select(h => h.Id));
        Assert.NotNull(history[0].Context);
        Assert.Equal(PayableErrors.OpenItemNotFound, missing.Code);
    }

    private static OpenItemsFilter Filter() =>
        new(null, null, null, null, null, null, null, null, null, null, null, null);

    private static CreateOpenItemCommand Create(Guid supplier) => new()
    {
        SupplierId = new Optional<Guid?>(supplier),
        Kind = new Optional<string?>("invoice"),
        DocumentNumber = new Optional<string?>("M-1"),
        DocumentDate = new Optional<string?>("2026-11-01"),
        DueDate = new Optional<string?>("2026-12-31"),
        Currency = new Optional<string?>("eur"),
        Amount = new Optional<decimal?>(100.495m),
        CreditorIban = new Optional<string?>("ch93 0076 2011 6238 5295 7"),
        SkontoPercentage = new Optional<decimal?>(2m),
        SkontoDays = new Optional<int?>(60),
        Notes = new Optional<string?>("Rent"),
    };

    private async Task<IReadOnlyList<OpenItemDto>> ListAsync(OpenItemsFilter? filter = null)
    {
        var result = await _harness.Send(new ListOpenItemsQuery(GridRequest.Default, filter ?? Filter()));
        return result.Page!.Items;
    }
}
