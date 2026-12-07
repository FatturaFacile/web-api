// <copyright file="GrIrPeriodCloserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrPeriodCloserTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly GrIrTestData _data;

    public GrIrPeriodCloserTests()
    {
        _data = new GrIrTestData(_harness);
        _harness.Today = new DateOnly(2026, 11, 15);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task PreviewAsync_ListsTheOpenGoodsWithoutWritingAnything()
    {
        var (order, line) = _data.AddLine(unitPrice: 10m);
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 4m);

        var preview = await Closer().PreviewAsync("2026-11", CancellationToken.None);

        Assert.Equal(("2026-11", new DateOnly(2026, 11, 30), new DateOnly(2026, 12, 1), "40.00", 1, "EUR"), (preview.PeriodKey, preview.PeriodEnd, preview.ReversalDate, preview.TotalAmount, preview.LineCount, preview.Currency));
        Assert.Equal("oic", preview.Accounts.AccountingStandard);
        Assert.Null(preview.ExistingRun);
        Assert.Empty(_harness.Repository<GrIrClosingRun>().Items);
    }

    [Fact]
    public async Task PreviewAsync_ShowsTheClosingThatAlreadyExists()
    {
        var existing = _data.AddRun("2026-11", 0m, new DateOnly(2026, 11, 30));

        var preview = await Closer().PreviewAsync("2026-11", CancellationToken.None);

        Assert.Equal(existing.Id, preview.ExistingRun!.Id);
        Assert.Empty(preview.ExistingRun.Lines!);
    }

    [Fact]
    public async Task PreviewAsync_AnInvalidPeriodIsRefused()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Closer().PreviewAsync("2026-13", CancellationToken.None));

        Assert.Contains("period", error.Errors.Keys);
    }

    [Fact]
    public async Task RunAsync_StoresTheClosingAndItsLinesWithAPendingReversal()
    {
        var (order, line) = _data.AddLine(unitPrice: 10m);
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 4m);
        var user = Guid.NewGuid();

        var result = await Closer().RunAsync("2026-11", user, CancellationToken.None);

        Assert.True(result.Created);
        Assert.Equal(("posted", "pending", "40.00", 1), (result.Run.Status, result.Run.ReversalStatus, result.Run.TotalAmount, result.Run.LineCount));
        Assert.Single(result.Run.Lines!);
        var stored = Assert.Single(_harness.Repository<GrIrClosingRun>().Items);
        Assert.Equal((_data.TenantId, user, _harness.Now, "EUR"), (stored.TenantId, stored.RunBy, stored.PostedAt, stored.Currency));
        var storedLine = Assert.Single(_harness.Repository<GrIrClosingLine>().Items);
        Assert.Equal((stored.Id, _data.TenantId, 4m, 40m), (storedLine.RunId, storedLine.TenantId, storedLine.OpenQuantity, storedLine.AmountBase));
    }

    [Fact]
    public async Task RunAsync_WithNothingToAccrueStoresAClosingWithoutReversal()
    {
        var result = await Closer().RunAsync("2026-11", null, CancellationToken.None);

        Assert.True(result.Created);
        Assert.Equal(("no_accrual", "not_required", "0.00"), (result.Run.Status, result.Run.ReversalStatus, result.Run.TotalAmount));
        Assert.Empty(_harness.Repository<GrIrClosingLine>().Items);
    }

    [Fact]
    public async Task RunAsync_AnExistingClosingIsReturnedAndNothingIsWritten()
    {
        var existing = _data.AddRun("2026-11", 40m, new DateOnly(2026, 11, 30));

        var result = await Closer().RunAsync("2026-11", null, CancellationToken.None);

        Assert.False(result.Created);
        Assert.Equal(existing.Id, result.Run.Id);
        Assert.Single(_harness.Repository<GrIrClosingRun>().Items);
    }

    [Fact]
    public async Task RunAsync_ReversesTheAccrualAtOnceWhenTheReversalDateHasCome()
    {
        _harness.Today = new DateOnly(2026, 12, 1);
        var (order, line) = _data.AddLine(unitPrice: 10m);
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 4m);

        var result = await Closer().RunAsync("2026-11", null, CancellationToken.None);

        Assert.Equal(("reversed", "posted"), (result.Run.Status, result.Run.ReversalStatus));
        Assert.Equal(_harness.Now, result.Run.ReversedAt);
    }

    [Fact]
    public async Task RunAsync_AnInvalidPeriodIsRefused()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Closer().RunAsync("nope", null, CancellationToken.None));

        Assert.Contains("period", error.Errors.Keys);
    }

    [Fact]
    public async Task Operations_WithoutATenantAreUnauthenticated()
    {
        _harness.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Closer().PreviewAsync("2026-11", CancellationToken.None));
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Closer().RunAsync("2026-11", null, CancellationToken.None));
    }

    [Fact]
    public async Task RunAsync_BooksTheAccrualInTheLedgerAndKeepsItsEntry()
    {
        var (order, line) = _data.AddLine(unitPrice: 10m);
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 4m);
        var entry = Guid.NewGuid();
        _harness.GrIrJournal.Setup(j => j.PostAccrualAsync(It.IsAny<GrIrClosingRun>(), It.IsAny<CancellationToken>())).ReturnsAsync(entry);

        var result = await Closer().RunAsync("2026-11", null, CancellationToken.None);

        Assert.Equal(entry, result.Run.JournalEntryId);
        Assert.Equal(entry, Assert.Single(_harness.Repository<GrIrClosingRun>().Items).JournalEntryId);
    }

    [Fact]
    public async Task RunAsync_ARefusedPostingLeavesNoClosingBehind()
    {
        var (order, line) = _data.AddLine(unitPrice: 10m);
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 4m);
        _harness.GrIrJournal.Setup(j => j.PostAccrualAsync(It.IsAny<GrIrClosingRun>(), It.IsAny<CancellationToken>())).ThrowsAsync(new RequestValidationException("Period closed."));

        await Assert.ThrowsAsync<RequestValidationException>(() => Closer().RunAsync("2026-11", null, CancellationToken.None));

        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private GrIrPeriodCloser Closer() => _harness.Service<GrIrPeriodCloser>();
}
