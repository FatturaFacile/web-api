// <copyright file="GrIrClosingReverserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrClosingReverserTests : IDisposable
{
    private static readonly DateOnly End = new(2026, 11, 30);

    private readonly ProcurementHarness _harness = new();
    private readonly GrIrTestData _data;

    public GrIrClosingReverserTests()
    {
        _data = new GrIrTestData(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task ReverseAsync_UsesThePlannedDateByDefault()
    {
        var run = _data.AddRun("2026-11", 40m, End);
        var user = Guid.NewGuid();

        await _harness.Service<GrIrClosingReverser>().ReverseAsync(run, "Invoice arrived", null, user, CancellationToken.None);

        Assert.Equal((GrIrClosingStatuses.Reversed, GrIrClosingStatuses.ReversalPosted, new DateOnly(2026, 12, 1), "Invoice arrived", user, _harness.Now), (run.Status, run.ReversalStatus, run.ReversalDate, run.ReversalReason, run.ReversedBy, run.ReversedAt));
    }

    [Fact]
    public async Task ReverseAsync_BooksTheReversalInTheLedgerAndKeepsItsEntry()
    {
        var run = _data.AddRun("2026-11", 40m, End);
        var entry = Guid.NewGuid();
        _harness.GrIrJournal.Setup(j => j.PostReversalAsync(run, new DateOnly(2026, 12, 1), "Invoice arrived", It.IsAny<CancellationToken>())).ReturnsAsync(entry);

        await _harness.Service<GrIrClosingReverser>().ReverseAsync(run, "Invoice arrived", null, null, CancellationToken.None);

        Assert.Equal(entry, run.ReversalJournalEntryId);
    }

    [Fact]
    public async Task ReverseAsync_AcceptsAnExplicitDateAfterThePeriodEnd()
    {
        var run = _data.AddRun("2026-11", 40m, End);

        await _harness.Service<GrIrClosingReverser>().ReverseAsync(run, null, new DateOnly(2027, 1, 15), null, CancellationToken.None);

        Assert.Equal(new DateOnly(2027, 1, 15), run.ReversalDate);
    }

    [Fact]
    public async Task ReverseAsync_ADateOnOrBeforeThePeriodEndIsRefused()
    {
        var run = _data.AddRun("2026-11", 40m, End);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service<GrIrClosingReverser>().ReverseAsync(run, null, End, null, CancellationToken.None));

        Assert.Contains("reversal_date", error.Errors.Keys);
        Assert.Equal(GrIrClosingStatuses.Posted, run.Status);
    }

    [Fact]
    public async Task ReverseAsync_AClosingWithoutAccrualIsRefused()
    {
        var run = _data.AddRun("2026-11", 0m, End);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service<GrIrClosingReverser>().ReverseAsync(run, null, null, null, CancellationToken.None));

        Assert.Contains("status", error.Errors.Keys);
    }

    [Fact]
    public async Task ReverseAsync_AClosingThatWasReversedIsRefused()
    {
        var run = _data.AddRun("2026-11", 40m, End);
        var reverser = _harness.Service<GrIrClosingReverser>();
        await reverser.ReverseAsync(run, null, null, null, CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => reverser.ReverseAsync(run, null, null, null, CancellationToken.None));

        Assert.Contains("status", error.Errors.Keys);
    }

    [Fact]
    public async Task ReverseWhenDueAsync_ReversesAPendingClosingWhoseDateHasCome()
    {
        var run = _data.AddRun("2026-11", 40m, End);

        await _harness.Service<GrIrClosingReverser>().ReverseWhenDueAsync(run, new DateOnly(2026, 12, 1), null, CancellationToken.None);

        Assert.Equal(GrIrClosingStatuses.ReversalPosted, run.ReversalStatus);
    }

    [Fact]
    public async Task ReverseWhenDueAsync_AReversalTheLedgerRefusesStaysPending()
    {
        var run = _data.AddRun("2026-11", 40m, End);
        _harness.GrIrJournal
            .Setup(j => j.PostReversalAsync(run, It.IsAny<DateOnly>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new RequestValidationException("Period locked."));

        await _harness.Service<GrIrClosingReverser>().ReverseWhenDueAsync(run, new DateOnly(2026, 12, 1), null, CancellationToken.None);

        Assert.Equal("pending", run.ReversalStatus);
    }

    [Fact]
    public async Task ReverseWhenDueAsync_LeavesAClosingThatIsNotDueOrNotPending()
    {
        var notDue = _data.AddRun("2026-11", 40m, End);
        var noAccrual = _data.AddRun("2026-10", 0m, new DateOnly(2026, 10, 31));
        var reverser = _harness.Service<GrIrClosingReverser>();

        await reverser.ReverseWhenDueAsync(notDue, new DateOnly(2026, 11, 30), null, CancellationToken.None);
        await reverser.ReverseWhenDueAsync(noAccrual, new DateOnly(2027, 1, 1), null, CancellationToken.None);

        Assert.Equal(GrIrClosingStatuses.ReversalPending, notDue.ReversalStatus);
        Assert.Equal(GrIrClosingStatuses.ReversalNotRequired, noAccrual.ReversalStatus);
    }

    [Fact]
    public async Task Methods_RejectANullClosing()
    {
        var reverser = _harness.Service<GrIrClosingReverser>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => reverser.ReverseAsync(null!, null, null, null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => reverser.ReverseWhenDueAsync(null!, End, null, CancellationToken.None));
    }
}
