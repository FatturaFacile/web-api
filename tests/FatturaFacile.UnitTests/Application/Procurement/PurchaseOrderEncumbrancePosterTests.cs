// <copyright file="PurchaseOrderEncumbrancePosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderEncumbrancePosterTests
{
    private readonly PostingHarness _harness = new();
    private readonly Mock<ITenantCalendar> _calendar = new();

    public PurchaseOrderEncumbrancePosterTests()
    {
        Today(new DateOnly(2026, 6, 10));
    }

    [Fact]
    public async Task CommitAsync_BooksTheCommitmentInTheManagementLedgerOnce()
    {
        var order = Order(110m);

        await Poster().CommitAsync(order, CancellationToken.None);
        await Poster().CommitAsync(order, CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal((JournalTypes.PurchaseOrderSource, JournalTypes.ManagementLedger, "ENC-PO-1"), (entry.SourceDocumentType, entry.LedgerType, entry.EntryNumber));
        Assert.Equal((110m, -110m), (_harness.NetDebit(_harness.Account("6990")), _harness.NetDebit(_harness.Account("3990"))));
    }

    [Fact]
    public async Task CommitAsync_AnOrderWorthNothingBooksNothing()
    {
        await Poster().CommitAsync(Order(0m), CancellationToken.None);

        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task CommitAsync_ADayWithoutAnOpenPeriodDoesNotRefuseTheApproval()
    {
        Today(new DateOnly(2035, 1, 1));

        await Poster().CommitAsync(Order(10m), CancellationToken.None);

        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task ReleaseAsync_ReversesTheCommitment()
    {
        var order = Order(110m);
        await Poster().CommitAsync(order, CancellationToken.None);

        await Poster().ReleaseAsync(order, "Cancelled", CancellationToken.None);

        Assert.Equal(2, _harness.Journals.Entries.Items.Count);
        Assert.Equal((0m, 0m), (_harness.NetDebit(_harness.Account("6990")), _harness.NetDebit(_harness.Account("3990"))));
    }

    [Fact]
    public async Task ReleaseAsync_AnOrderWithoutACommitmentBooksNothing()
    {
        await Poster().ReleaseAsync(Order(110m), "Cancelled", CancellationToken.None);

        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task Methods_RefuseMissingArguments()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().CommitAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().ReleaseAsync(null!, "x", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().ReleaseAsync(Order(1m), null!, CancellationToken.None));
    }

    private static PurchaseOrder Order(decimal total)
    {
        var order = new PurchaseOrder(Guid.NewGuid(), "PO-1", new DateOnly(2026, 6, 1), "EUR");
        order.SetTotals(total, 0m, total);
        return order;
    }

    private void Today(DateOnly date) => _calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(date);

    private PurchaseOrderEncumbrancePoster Poster() =>
        new(_harness.Poster, _harness.DefaultAccounts, _calendar.Object, NullLogger<PurchaseOrderEncumbrancePoster>.Instance);
}
