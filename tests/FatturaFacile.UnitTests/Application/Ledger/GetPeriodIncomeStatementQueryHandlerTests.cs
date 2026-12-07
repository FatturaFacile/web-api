// <copyright file="GetPeriodIncomeStatementQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetPeriodIncomeStatementQueryHandlerTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task Handle_BuildsTheIncomeStatementOfThePeriod()
    {
        _harness.SeedYear();

        var report = await Handler().Handle(new GetPeriodIncomeStatementQuery { FiscalPeriodId = _harness.Period(1).Id }, CancellationToken.None);

        Assert.Equal(("2026-01-01", "2026-01-31"), (report.From, report.To));
        Assert.Equal(("500.0000", "350.0000"), (report.Revenue.Total, report.NetIncome));
    }

    [Fact]
    public async Task Handle_ThrowsForAnUnknownPeriod() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetPeriodIncomeStatementQuery { FiscalPeriodId = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetPeriodIncomeStatementQueryHandler Handler() => new(_harness.Calendar, _harness.Reports.Income);
}
