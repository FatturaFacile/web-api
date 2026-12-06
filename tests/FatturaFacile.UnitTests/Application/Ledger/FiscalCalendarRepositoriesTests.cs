// <copyright file="FiscalCalendarRepositoriesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class FiscalCalendarRepositoriesTests
{
    [Fact]
    public void TheBundle_ExposesTheRepositoriesItWasBuiltWith()
    {
        var harness = new LedgerHarness();
        var repos = harness.CalendarRepositories;

        Assert.Same(harness.FiscalYears, repos.Years);
        Assert.Same(harness.FiscalPeriods, repos.Periods);
        Assert.Same(harness.PeriodLocks, repos.Locks);
        Assert.Same(harness.ClosingRuns, repos.Runs);
        Assert.Same(harness.YearStages, repos.Stages);
    }
}
