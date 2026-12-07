// <copyright file="GetCashFlowPreparationQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetCashFlowPreparationQueryHandlerTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task Handle_BuildsTheCashFlowOfThePeriod()
    {
        _harness.Classify();
        _harness.SeedYear();

        var report = await Handler().Handle(new GetCashFlowPreparationQuery { FiscalPeriodId = _harness.Period(1).Id }, CancellationToken.None);

        Assert.Equal((_harness.Period(1).Id, null), (report.FiscalPeriodId, report.FiscalYearId));
        Assert.Equal(("350.0000", "1000.0000", true), (report.NetIncome, report.NetCashChange, report.IsReconciled));
    }

    [Fact]
    public async Task Handle_ThrowsForAnUnknownPeriod() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetCashFlowPreparationQuery { FiscalPeriodId = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetCashFlowPreparationQueryHandler Handler() => new(_harness.Calendar, _harness.CashFlow);
}
