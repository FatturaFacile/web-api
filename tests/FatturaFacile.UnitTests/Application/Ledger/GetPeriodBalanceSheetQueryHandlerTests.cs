// <copyright file="GetPeriodBalanceSheetQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetPeriodBalanceSheetQueryHandlerTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task Handle_BuildsTheBalanceSheetAtTheEndOfThePeriod()
    {
        _harness.SeedYear();

        var report = await Handler().Handle(new GetPeriodBalanceSheetQuery { FiscalPeriodId = _harness.Period(1).Id }, CancellationToken.None);

        Assert.Equal("2026-01-31", report.AsOf);
        Assert.Equal(("1430.0000", "350.0000", true), (report.TotalAssets, report.CurrentResult, report.IsBalanced));
    }

    [Fact]
    public async Task Handle_ThrowsForAnUnknownPeriod() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetPeriodBalanceSheetQuery { FiscalPeriodId = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetPeriodBalanceSheetQueryHandler Handler() => new(_harness.Calendar, _harness.Reports.Balance);
}
