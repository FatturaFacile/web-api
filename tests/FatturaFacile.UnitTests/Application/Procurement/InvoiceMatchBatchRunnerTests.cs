// <copyright file="InvoiceMatchBatchRunnerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchBatchRunnerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public InvoiceMatchBatchRunnerTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Run_MatchesTheInvoicesWithoutACurrentRunThatReferenceAnOrder()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        var good = Linked(supplier, order, unitPrice: 5m);
        var bad = Linked(supplier, order, unitPrice: 9m);
        var unreferenced = _data.AddInvoice(supplier, 99m, 99m).Invoice;

        var summary = await Runner().RunAsync(null, 100, includeUnreferenced: false, _harness.ActingUser, CancellationToken.None);

        Assert.Equal((2, 1, 1, 1), (summary.Processed, summary.Matched, summary.Blocked, summary.Skipped));
        Assert.Equal(2, summary.RunIds.Count);
        Assert.All(_harness.Repository<InvoiceMatchingRun>().Items, r => Assert.Equal(MatchTriggers.Batch, r.Trigger));
        Assert.DoesNotContain(_harness.Repository<InvoiceMatchingRun>().Items, r => r.PassiveInvoiceId == unreferenced.Id);
        Assert.Equal(2, _harness.Repository<InvoiceMatchingRun>().Items.Count(r => r.PassiveInvoiceId == good.Id || r.PassiveInvoiceId == bad.Id));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Run_IncludingTheUnreferencedOnesBlocksThemAsUnmatched()
    {
        var (supplier, _, _) = _data.AddOrder(1m, 1m);
        _ = _data.AddInvoice(supplier, 99m, 99m);

        var summary = await Runner().RunAsync(null, 100, includeUnreferenced: true, null, CancellationToken.None);

        Assert.Equal((1, 0, 1, 0), (summary.Processed, summary.Matched, summary.Blocked, summary.Skipped));
    }

    [Fact]
    public async Task Run_SkipsCreditNotesInvoicesThatAlreadyHaveACurrentRunAndOtherSuppliers()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        var (otherSupplier, otherOrder, _) = _data.AddOrder();
        var credit = _data.AddInvoice(supplier, documentType: "TD04").Invoice;
        credit.LinkPurchaseOrder(order.Id);
        var done = Linked(supplier, order);
        _ = _harness.AddMatchRun(done, order);
        var other = Linked(otherSupplier, otherOrder);
        var wanted = Linked(supplier, order);

        var summary = await Runner().RunAsync(supplier, 100, includeUnreferenced: false, null, CancellationToken.None);

        Assert.Equal(1, summary.Processed);
        Assert.Equal(wanted.Id, _harness.Repository<InvoiceMatchingRun>().Items.Single(r => summary.RunIds.Contains(r.Id)).PassiveInvoiceId);
        Assert.DoesNotContain(_harness.Repository<InvoiceMatchingRun>().Items, r => r.PassiveInvoiceId == other.Id || r.PassiveInvoiceId == credit.Id);
    }

    [Fact]
    public async Task Run_TheLimitIsClampedAndTheOldestInvoicesComeFirst()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        _ = Linked(supplier, order);
        _ = Linked(supplier, order);

        var tooSmall = await Runner().RunAsync(null, 0, includeUnreferenced: false, null, CancellationToken.None);
        var generous = await Runner().RunAsync(null, 10_000, includeUnreferenced: false, null, CancellationToken.None);

        Assert.Equal(1, tooSmall.Processed);
        Assert.Equal(1, generous.Processed);
    }

    [Fact]
    public void TheLimitsAreDocumented()
    {
        Assert.Equal(100, InvoiceMatchBatchRunner.DefaultLimit);
        Assert.Equal(500, InvoiceMatchBatchRunner.MaxLimit);
    }

    private PassiveInvoice Linked(Guid supplier, PurchaseOrder order, decimal unitPrice = 5m)
    {
        var (invoice, _) = _data.AddInvoice(supplier, 10m, unitPrice);
        invoice.LinkPurchaseOrder(order.Id);
        return invoice;
    }

    private InvoiceMatchBatchRunner Runner() => _harness.Service<InvoiceMatchBatchRunner>();
}
