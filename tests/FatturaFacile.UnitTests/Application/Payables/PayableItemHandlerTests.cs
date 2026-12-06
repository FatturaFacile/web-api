// <copyright file="PayableItemHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class PayableItemHandlerTests : IDisposable
{
    private readonly PayablesHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task List_SyncsTheUnsettledInvoicesIntoItems()
    {
        var supplier = _harness.AddSupplier("Acme Supplies");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 200m, due: "2027-02-01");
        _ = _harness.AddInvoice(supplier.Id, "PAID", 50m, paid: 61m);

        var items = await _harness.ItemsAsync();

        Assert.Equal(["A-1", "A-2"], items.Select(i => i.DocumentNumber).Order(StringComparer.Ordinal));
        var first = items.Single(i => string.Equals(i.DocumentNumber, "A-1", StringComparison.Ordinal));
        Assert.Equal((supplier.Id, "Acme Supplies", "CH9300762011623852957"), (first.SupplierId, first.SupplierName, first.SupplierIban));
        Assert.Equal(("xml_invoice", "open", "EUR", 122m, 122m), (first.DocumentType, first.Status, first.Currency, first.OriginalAmount, first.OpenAmount));
        Assert.Null(first.Skonto);
        Assert.Null(first.BatchId);
        Assert.Null(first.BlockHistory);
    }

    [Fact]
    public async Task List_AppliesTheFilters()
    {
        var one = _harness.AddSupplier("One");
        var two = _harness.AddSupplier("Two");
        _ = _harness.AddInvoice(one.Id, "A-1", 100m, due: "2026-04-05");
        _ = _harness.AddInvoice(two.Id, "B-1", 100m, due: "2026-09-05");
        _ = _harness.AddInvoice(two.Id, "CN-1", 10m, due: "2026-09-05", documentType: "TD04");
        _ = _harness.AddInvoice(two.Id, "QR-1", 10m, due: "2026-09-05", qr: "SPC\r\n0200\r\n1\r\nCH93");

        Assert.Equal(4, (await _harness.ItemsAsync()).Count);
        Assert.Equal(["B-1", "CN-1", "QR-1"], (await _harness.ItemsAsync(PayablesHarness.ItemFilter(supplierId: two.Id.ToString("D")))).Select(i => i.DocumentNumber).Order(StringComparer.Ordinal));
        Assert.Equal(4, (await _harness.ItemsAsync(PayablesHarness.ItemFilter(status: "open", currency: "eur", openOnly: "true"))).Count);
        Assert.Empty(await _harness.ItemsAsync(PayablesHarness.ItemFilter(status: "in_batch")));
        Assert.Equal("CN-1", Assert.Single(await _harness.ItemsAsync(PayablesHarness.ItemFilter(documentType: "credit_note"))).DocumentNumber);
        Assert.Equal("QR-1", Assert.Single(await _harness.ItemsAsync(PayablesHarness.ItemFilter(documentType: "qr_bill"))).DocumentNumber);
        Assert.Equal(2, (await _harness.ItemsAsync(PayablesHarness.ItemFilter(documentType: "xml_invoice"))).Count);
        Assert.Equal("A-1", Assert.Single(await _harness.ItemsAsync(PayablesHarness.ItemFilter(dueTo: "2026-05-01"))).DocumentNumber);
        Assert.Equal(3, (await _harness.ItemsAsync(PayablesHarness.ItemFilter(dueFrom: "2026-06-01"))).Count);
        Assert.Equal("a-1", Assert.Single(await _harness.ItemsAsync(PayablesHarness.ItemFilter(search: " A-1 "))).DocumentNumber, ignoreCase: true);
        Assert.Empty(await _harness.ItemsAsync(PayablesHarness.ItemFilter(currency: "CHF")));
    }

    [Fact]
    public async Task List_WithSkontoOnly_KeepsTheItemsThatStillEarnTheDiscount()
    {
        var supplier = _harness.AddSupplier("Acme");
        var other = _harness.AddSupplier("Other");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(other.Id, "B-1", 100m);
        _ = _harness.AddAgreement(supplier.Id);

        var eligible = await _harness.ItemsAsync(PayablesHarness.ItemFilter(skontoOnly: "1"));
        var all = await _harness.ItemsAsync(PayablesHarness.ItemFilter(skontoOnly: "0"));

        var item = Assert.Single(eligible);
        Assert.Equal("A-1", item.DocumentNumber);
        Assert.NotNull(item.Skonto);
        Assert.True(item.Skonto.Savings > 0m);
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public async Task Summary_TotalsTheOpenInvoicesOfTheDefaultCurrency()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(supplier.Id, "A-2", 100m, due: "2027-03-01");
        _ = _harness.AddInvoice(supplier.Id, "CN-1", 10m, documentType: "TD04");
        _ = _harness.AddAgreement(supplier.Id);
        var blocked = (await _harness.ItemsAsync(PayablesHarness.ItemFilter(search: "A-2"))).Single();
        _ = await _harness.Send(new BlockPayableItemCommand(blocked.Id) { Kind = new Optional<string?>("block"), Reason = new Optional<string?>("Check") });

        var summary = await _harness.Send(new GetPayablesSummaryQuery(new PayablesAgingFilter(null, null, null, null, null)));
        var other = await _harness.Send(new GetPayablesSummaryQuery(new PayablesAgingFilter(null, null, "chf", null, null)));

        Assert.Equal(("EUR", 244m, 122m, 1), (summary.Currency, summary.TotalOpen, summary.TotalOverdue, summary.BlockedCount));
        Assert.True(summary.SkontoSavings > 0m);
        Assert.Equal(("CHF", 0m), (other.Currency, other.TotalOpen));
    }

    [Fact]
    public async Task Show_ReturnsTheItemOrFailsWith404()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = (await _harness.ItemsAsync()).Single().Id;

        var item = await _harness.Send(new GetPayableItemQuery(id));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetPayableItemQuery(Guid.NewGuid())));

        Assert.Equal(id, item.Id);
        Assert.Empty(item.BlockHistory!);
        Assert.Equal(PayableErrors.OpenItemNotFound, missing.Code);
    }

    [Fact]
    public async Task Block_PutsTheItemOnHoldAndKeepsTheHistory()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = (await _harness.ItemsAsync()).Single().Id;

        var disputed = await _harness.Send(new BlockPayableItemCommand(id) { Kind = new Optional<string?>("dispute"), Reason = new Optional<string?>("Wrong price") });
        var again = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new BlockPayableItemCommand(id) { Kind = new Optional<string?>("block"), Reason = new Optional<string?>("Again") }));
        var released = await _harness.Send(new ReleasePayableItemCommand(id) { Reason = new Optional<string?>("Credit note received") });
        var blocked = await _harness.Send(new BlockPayableItemCommand(id) { Kind = new Optional<string?>("block"), Reason = new Optional<string?>("Audit") });

        Assert.Equal(("disputed", "Wrong price"), (disputed.Status, disputed.BlockReason));
        var entry = Assert.Single(disputed.BlockHistory!);
        Assert.Equal(("dispute", "Wrong price"), (entry.Kind, entry.Reason));
        Assert.Equal(PayableErrors.OpenItemAlreadyHeld, again.Code);
        Assert.Equal("open", released.Status);
        Assert.Null(released.BlockReason);
        Assert.Equal(["dispute", "release"], released.BlockHistory!.Select(h => h.Kind));
        Assert.Equal("blocked", blocked.Status);
        Assert.Equal(3, blocked.BlockHistory!.Count);
    }

    [Fact]
    public async Task Block_RefusesSettledItemsAndUnknownItems()
    {
        var supplier = _harness.AddSupplier("Acme");
        var invoice = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = (await _harness.ItemsAsync()).Single().Id;
        invoice.ApplyPaid(122m);

        var settled = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new BlockPayableItemCommand(id) { Kind = new Optional<string?>("block"), Reason = new Optional<string?>("Late") }));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new BlockPayableItemCommand(Guid.NewGuid()) { Kind = new Optional<string?>("block"), Reason = new Optional<string?>("Late") }));

        Assert.Equal(PayableErrors.OpenItemSettled, settled.Code);
        Assert.Equal(PayableErrors.OpenItemNotFound, missing.Code);
    }

    [Fact]
    public async Task Release_RefusesAnItemThatIsNotHeld()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var id = (await _harness.ItemsAsync()).Single().Id;

        var notHeld = await Assert.ThrowsAsync<ConflictException>(() => _harness.Send(new ReleasePayableItemCommand(id) { Reason = new Optional<string?>("Nothing") }));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ReleasePayableItemCommand(Guid.NewGuid()) { Reason = new Optional<string?>("Nothing") }));

        Assert.Equal(PayableErrors.OpenItemNotHeld, notHeld.Code);
        Assert.Equal(PayableErrors.OpenItemNotFound, missing.Code);
    }

    [Fact]
    public async Task Release_OfAnItemReservedByARun_ReturnsToTheBatch()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var batch = await _harness.CreateBatchAsync();
        var id = (await _harness.ItemsAsync()).Single().Id;
        _ = await _harness.Send(new BlockPayableItemCommand(id) { Kind = new Optional<string?>("block"), Reason = new Optional<string?>("Check") });

        var released = await _harness.Send(new ReleasePayableItemCommand(id) { Reason = new Optional<string?>("Checked") });

        Assert.Equal("in_batch", released.Status);
        Assert.Equal(Guid.Parse(batch.Id), released.BatchId);
    }

    [Fact]
    public async Task Release_OfAnItemWhoseRunWasCancelled_GoesBackToOpen()
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        var batch = await _harness.CreateBatchAsync();
        var id = (await _harness.ItemsAsync()).Single().Id;
        _ = await _harness.Send(new BlockPayableItemCommand(id) { Kind = new Optional<string?>("dispute"), Reason = new Optional<string?>("Check") });
        _ = await _harness.Send(new CancelPayableBatchCommand(Guid.Parse(batch.Id)));

        var released = await _harness.Send(new ReleasePayableItemCommand(id) { Reason = new Optional<string?>("Checked") });

        Assert.Equal("open", released.Status);
        Assert.Null(released.BatchId);
    }
}
