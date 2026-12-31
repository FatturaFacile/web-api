// <copyright file="YearEndPreconditionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Treasury;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger.Periods;

/// <summary>
/// What has to be finished before a year can close: the controlled subledgers and the currency revaluation.
/// </summary>
public sealed class YearEndPreconditionsTests
{
    private static readonly DateOnly YearEnd = new(2026, 12, 31);
    private readonly FxRevaluationHarness _harness = new();

    [Fact]
    public async Task OpenSubledgers_AreTheControlledOnesNotLockedInEveryPeriod()
    {
        var year = _harness.Ledger.AddCalendarYear(2025);
        var january = _harness.Ledger.AddPeriod(year, 1);
        var february = _harness.Ledger.AddPeriod(year, 2);
        foreach (var module in FiscalCalendarRules.ControlledSubledgers)
        {
            _harness.Ledger.PeriodLocks.Items.Add(new PeriodLock(january.Id, module, Guid.NewGuid(), _harness.Ledger.Now));
        }

        _harness.Ledger.PeriodLocks.Items.Add(new PeriodLock(february.Id, "AR", Guid.NewGuid(), _harness.Ledger.Now));

        var open = await Preconditions().OpenSubledgersAsync([january, february], CancellationToken.None);

        Assert.Equal(["AP", "INVENTORY", "FIXED_ASSETS"], open);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Preconditions().OpenSubledgersAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Revaluation_IsPendingUntilEveryForeignGroupWasRevalued()
    {
        Assert.False(await Preconditions().IsRevaluationPendingAsync(YearEnd, CancellationToken.None));
        _ = await _harness.PostReceivableAsync(100m, 0.9m);
        Assert.True(await Preconditions().IsRevaluationPendingAsync(YearEnd, CancellationToken.None));

        foreach (var group in await _harness.Reader.ReadGroupsAsync("EUR", YearEnd, currency: null, CancellationToken.None))
        {
            _harness.Revaluations.Items.Add(new FxRevaluation(YearEnd, group.Side, group.Currency, group.AccountId, 0.95m, group.Open, 90m, 95m, 5m, 1));
        }

        Assert.False(await Preconditions().IsRevaluationPendingAsync(YearEnd, CancellationToken.None));
    }

    private YearEndPreconditions Preconditions() =>
        new(_harness.Ledger.PeriodLocks, _harness.Reader, _harness.Revaluations, new InMemoryRepository<CurrencyFxRevaluation>(), _harness.Journals.Currency);
}
