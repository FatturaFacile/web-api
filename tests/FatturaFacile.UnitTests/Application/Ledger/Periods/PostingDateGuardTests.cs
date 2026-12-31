// <copyright file="PostingDateGuardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Behaviors;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Ledger.Periods;

/// <summary>
/// The posting date guard and the pipeline behavior that calls it.
/// </summary>
public sealed class PostingDateGuardTests
{
    private readonly LedgerHarness _harness = new();

    [Theory]
    [InlineData(1)]
    [InlineData(31)]
    public async Task EnsureCanPost_TheFirstAndLastDayOfAPeriodBelongToIt(int day)
    {
        var year = _harness.AddYearWithoutPeriods();
        var january = _harness.AddPeriod(year, 1);
        _ = _harness.AddPeriod(year, 2);
        january.Close();

        var error = await Assert.ThrowsAsync<PeriodLockedException>(() => Post(new DateOnly(2026, 1, day)));
        await Post(new DateOnly(2026, 2, 1));

        Assert.Equal(PeriodLockedException.PeriodLockedCode, error.Code);
    }

    [Fact]
    public async Task EnsureCanPost_ADateOfNoPeriodIsLeftToTheDocumentRules() =>
        Assert.Null(await Record.ExceptionAsync(() => Post(new DateOnly(2040, 1, 1))));

    [Fact]
    public async Task EnsureCanPost_ASoftClosedPeriodTakesPostingsOfPrivilegedCallersOnly()
    {
        var period = _harness.AddPeriod(_harness.AddYearWithoutPeriods(), 1);
        period.SoftClose();

        await Post(new DateOnly(2026, 1, 15));
        _ = _harness.Permissions.Revoked.Add(PermissionCatalog.PeriodLock);

        _ = await Assert.ThrowsAsync<PeriodLockedException>(() => Post(new DateOnly(2026, 1, 15)));
    }

    [Fact]
    public async Task EnsureCanPost_ALockedGeneralLedgerRefusesAnOpenPeriod()
    {
        var period = _harness.AddPeriod(_harness.AddYearWithoutPeriods(), 1);
        _harness.PeriodLocks.Items.Add(new PeriodLock(period.Id, "GL", Guid.NewGuid(), _harness.Now));

        _ = await Assert.ThrowsAsync<PeriodLockedException>(() => Post(new DateOnly(2026, 1, 15)));
    }

    [Fact]
    public async Task TryReserve_AdvancesTheCounterOfAnAcceptingPeriodOnly()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);

        Assert.True(await _harness.Guard.TryReserveAsync(period, "GL", CancellationToken.None));
        period.Close();

        Assert.False(await _harness.Guard.TryReserveAsync(period, "GL", CancellationToken.None));
        Assert.Equal(1L, period.PostingSequence);
    }

    [Fact]
    public void ForLedger_PrefersThePeriodsOfTheLedgerOverTheStatutoryOnes()
    {
        var year = _harness.AddCalendarYear();
        var statutory = _harness.AddPeriod(year, 1);
        var tax = _harness.AddPeriod(year, 2);
        tax.AssignLedger(JournalTypes.TaxLedger);

        Assert.Same(tax, Assert.Single(PostingDateGuard.ForLedger([statutory, tax], JournalTypes.TaxLedger)));
        Assert.Same(statutory, Assert.Single(PostingDateGuard.ForLedger([statutory, tax], JournalTypes.IfrsLedger)));
    }

    [Fact]
    public async Task Guard_RejectsMissingArguments()
    {
        _ = await Assert.ThrowsAsync<ArgumentException>(() => _harness.Guard.EnsureCanPostAsync(new DateOnly(2026, 1, 1), " ", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Guard.AcceptsAsync(null!, "GL", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Guard.TryReserveAsync(null!, "GL", CancellationToken.None));
    }

    [Theory]
    [InlineData(null, JournalTypes.StatutoryLedger)]
    [InlineData(JournalTypes.TaxLedger, JournalTypes.TaxLedger)]
    public async Task Behavior_ChecksThePostingDateBeforeTheHandler(string? ledger, string expected)
    {
        var guard = new Mock<IPostingDateGuard>();
        var date = new DateOnly(2026, 3, 1);

        var result = await new PostingDateGuardBehavior<PostingRequest, int>(guard.Object)
            .Handle(new PostingRequest(date, ledger), _ => Task.FromResult(7), CancellationToken.None);

        Assert.Equal(7, result);
        guard.Verify(g => g.EnsureCanPostAsync(date, expected, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Behavior_StopsARefusedRequestAndSkipsOneWithoutDate()
    {
        var guard = new Mock<IPostingDateGuard>();
        guard.Setup(g => g.EnsureCanPostAsync(It.IsAny<DateOnly>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new PeriodLockedException());
        var behavior = new PostingDateGuardBehavior<PostingRequest, int>(guard.Object);
        var handled = 0;

        _ = await Assert.ThrowsAsync<PeriodLockedException>(() =>
            behavior.Handle(new PostingRequest(new DateOnly(2026, 3, 1), null), _ => Task.FromResult(++handled), CancellationToken.None));
        _ = await behavior.Handle(new PostingRequest(null, null), _ => Task.FromResult(++handled), CancellationToken.None);

        Assert.Equal(1, handled);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => behavior.Handle(null!, _ => Task.FromResult(0), CancellationToken.None));
    }

    private Task Post(DateOnly date) => _harness.Guard.EnsureCanPostAsync(date, JournalTypes.StatutoryLedger, CancellationToken.None);

    private sealed record PostingRequest(DateOnly? PostingDate, string? LedgerType) : IRequest<int>, IPostsToLedger;
}
