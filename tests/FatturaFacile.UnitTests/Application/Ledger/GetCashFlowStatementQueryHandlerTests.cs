// <copyright file="GetCashFlowStatementQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetCashFlowStatementQueryHandlerTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task Handle_BuildsTheCashFlowOfTheFiscalYear()
    {
        _harness.Classify();
        _harness.SeedYear();

        var report = await Handler().Handle(new GetCashFlowStatementQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None);

        Assert.Equal((null, (Guid?)_harness.Year.Id), (report.FiscalPeriodId, report.FiscalYearId));
        Assert.Equal(("2026-01-01", "2026-12-31", "350.0000", true), (report.From, report.To, report.NetIncome, report.IsReconciled));
    }

    [Fact]
    public async Task Handle_ThrowsForAnUnknownYear() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetCashFlowStatementQuery { FiscalYearId = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetCashFlowStatementQueryHandler Handler() => new(_harness.Calendar, _harness.CashFlow);
}
