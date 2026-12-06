// <copyright file="InvoiceMatchRunWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchRunWriterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;
    private readonly Mock<IInvoiceHoldGateway> _holds = new();

    public InvoiceMatchRunWriterTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
        _ = _holds.Setup(h => h.HoldAsync(It.IsAny<Guid>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = _holds.Setup(h => h.ReleaseAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Store_AMatchedResultIsSavedWithItsLinesAndReleasesTheInvoice()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);
        var result = Result(InvoiceMatchStatuses.Matched, 0m, Line(1, InvoiceMatchLineStatuses.Matched), Line(2, InvoiceMatchLineStatuses.Matched));

        var run = await Writer().StoreAsync(invoice, result, new MatchStoreOrigin(order, MatchTriggers.Manual, "explicit", "PO-1", _harness.ActingUser), CancellationToken.None);

        Assert.Equal((InvoiceMatchStatuses.Matched, order.Id, supplier, MatchTriggers.Manual), (run.Status, run.PurchaseOrderId, run.SupplierId, run.Trigger));
        Assert.Equal(("explicit", "PO-1", _harness.Now), (run.ReferenceSource, run.ReferenceValue, run.EvaluatedAt));
        Assert.True(run.IsCurrent);
        Assert.Equal([1, 2], _harness.Repository<InvoiceMatchLine>().Items.Select(l => l.LineNumber));
        Assert.Equal((order.Id, InvoiceMatchStatuses.Matched), (invoice.PurchaseOrderId, invoice.MatchStatus));
        _holds.Verify(h => h.ReleaseAsync(invoice.Id, InvoiceMatchStatuses.Matched, It.IsAny<CancellationToken>()), Times.Once);
        _holds.Verify(h => h.HoldAsync(It.IsAny<Guid>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Store_ABlockingResultHoldsTheInvoiceWithTheVarianceAsTheReason()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);

        var run = await Writer().StoreAsync(invoice, Result(InvoiceMatchStatuses.BlockedDiscrepancy, 12.5m), new MatchStoreOrigin(order, MatchTriggers.Auto, "none", null, null), CancellationToken.None);

        Assert.True(run.IsBlocking);
        Assert.NotNull(run.BlockedAt);
        Assert.Equal(InvoiceMatchStatuses.BlockedDiscrepancy, invoice.MatchStatus);
        _holds.Verify(h => h.HoldAsync(invoice.Id, false, "blocked_discrepancy (variance 12.50 EUR)", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Store_APendingCreditNoteResultOpensADispute()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);

        _ = await Writer().StoreAsync(invoice, Result(InvoiceMatchStatuses.PendingCreditNote), new MatchStoreOrigin(order, MatchTriggers.Manual, "none", null, null), CancellationToken.None);

        _holds.Verify(h => h.HoldAsync(invoice.Id, true, It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Store_ARunWithoutAnOrderLeavesTheInvoiceLinkAlone()
    {
        var (supplier, _, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);

        var run = await Writer().StoreAsync(invoice, Result(InvoiceMatchStatuses.Matched), new MatchStoreOrigin(null, MatchTriggers.Auto, "none", null, null), CancellationToken.None);

        Assert.Null(run.PurchaseOrderId);
        Assert.Null(invoice.PurchaseOrderId);
    }

    [Fact]
    public async Task Store_SupersedesThePreviousCurrentRun()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);
        var origin = new MatchStoreOrigin(order, MatchTriggers.Manual, "none", null, null);
        var first = await Writer().StoreAsync(invoice, Result(InvoiceMatchStatuses.BlockedDiscrepancy), origin, CancellationToken.None);

        var second = await Writer().StoreAsync(invoice, Result(InvoiceMatchStatuses.Matched), origin, CancellationToken.None);

        Assert.False(first.IsCurrent);
        Assert.True(second.IsCurrent);
        Assert.Equal(2, _harness.Repository<InvoiceMatchingRun>().Items.Count);
    }

    [Fact]
    public async Task Release_ClearsTheBlockOfTheInvoiceAndStampsTheRun()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);
        var run = await Writer().StoreAsync(invoice, Result(InvoiceMatchStatuses.BlockedDiscrepancy), new MatchStoreOrigin(order, MatchTriggers.Manual, "none", null, null), CancellationToken.None);

        await Writer().ReleaseAsync(run, InvoiceMatchStatuses.OverrideApproved, CancellationToken.None);

        Assert.Equal(InvoiceMatchStatuses.OverrideApproved, run.Status);
        Assert.NotNull(run.ReleasedAt);
        Assert.Equal(InvoiceMatchStatuses.OverrideApproved, invoice.MatchStatus);
        _holds.Verify(h => h.ReleaseAsync(invoice.Id, InvoiceMatchStatuses.OverrideApproved, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Release_ToleratesARunWhoseInvoiceIsGone()
    {
        var run = new InvoiceMatchingRun(Guid.NewGuid(), InvoiceMatchTypes.ThreeWay, InvoiceMatchStatuses.BlockedDiscrepancy, _harness.Now);
        _harness.Repository<InvoiceMatchingRun>().Items.Add(run);

        await Writer().ReleaseAsync(run, InvoiceMatchStatuses.Resolved, CancellationToken.None);

        Assert.Equal(InvoiceMatchStatuses.Resolved, run.Status);
        _holds.Verify(h => h.ReleaseAsync(run.PassiveInvoiceId, InvoiceMatchStatuses.Resolved, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkPendingCreditNote_BlocksTheInvoiceAndOpensADispute()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);
        var run = await Writer().StoreAsync(invoice, Result(InvoiceMatchStatuses.BlockedDiscrepancy), new MatchStoreOrigin(order, MatchTriggers.Manual, "none", null, null), CancellationToken.None);

        await Writer().MarkPendingCreditNoteAsync(run, "Awaiting a credit note", CancellationToken.None);

        Assert.Equal(InvoiceMatchStatuses.PendingCreditNote, run.Status);
        Assert.Equal(InvoiceMatchStatuses.PendingCreditNote, invoice.MatchStatus);
        _holds.Verify(h => h.HoldAsync(invoice.Id, true, "Awaiting a credit note", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkPendingCreditNote_ToleratesARunWhoseInvoiceIsGone()
    {
        var run = new InvoiceMatchingRun(Guid.NewGuid(), InvoiceMatchTypes.ThreeWay, InvoiceMatchStatuses.BlockedDiscrepancy, _harness.Now);
        _harness.Repository<InvoiceMatchingRun>().Items.Add(run);

        await Writer().MarkPendingCreditNoteAsync(run, "Reason", CancellationToken.None);

        Assert.Equal(InvoiceMatchStatuses.PendingCreditNote, run.Status);
    }

    [Fact]
    public async Task TheMethods_RejectMissingArguments()
    {
        var writer = Writer();
        var origin = new MatchStoreOrigin(null, MatchTriggers.Auto, "none", null, null);
        var (supplier, _, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);
        var run = new InvoiceMatchingRun(invoice.Id, InvoiceMatchTypes.ThreeWay, InvoiceMatchStatuses.Matched, _harness.Now);

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.StoreAsync(null!, Result(InvoiceMatchStatuses.Matched), origin, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.StoreAsync(invoice, null!, origin, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.StoreAsync(invoice, Result(InvoiceMatchStatuses.Matched), null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.ReleaseAsync(null!, "x", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.ReleaseAsync(run, null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.MarkPendingCreditNoteAsync(null!, "x", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.MarkPendingCreditNoteAsync(run, null!, CancellationToken.None));
    }

    private static MatchLineResult Line(int number, string status) =>
        new(number, Guid.NewGuid(), Guid.NewGuid(), "Line " + number.ToString(System.Globalization.CultureInfo.InvariantCulture), status, new InvoiceMatchLineFigures(true, 1m, 1m, 0m, 1m, 5m, 5m, 0m, 0m, 0m, 0m, 0m, 0m, 0m), null, []);

    private static MatchResult Result(string status, decimal variance = 0m, params MatchLineResult[] lines) =>
        new(InvoiceMatchTypes.ThreeWay, status, lines, ["Reason"], new InvoiceMatchFigures(100m, 100m, 100m + variance, variance, 1m, 0m, 0m, lines.Length, 0, "EUR"), []);

    private InvoiceMatchRunWriter Writer() => new(
        _harness.Repository<InvoiceMatchingRun>(),
        _harness.Repository<InvoiceMatchLine>(),
        _harness.Repository<FatturaFacile.Domain.Purchases.PassiveInvoice>(),
        _holds.Object,
        _harness.Clock.Object);
}
