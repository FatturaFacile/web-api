// <copyright file="GetIncomeStatementReportQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetIncomeStatementReportQueryHandlerTests
{
    private readonly ReportHarness _harness = new();

    [Fact]
    public async Task Handle_BuildsTheIncomeStatement()
    {
        _ = _harness.AddPair(new DateOnly(2026, 1, 15), _harness.Cash, _harness.Sales, 100m);

        var report = await Handler().Handle(new GetIncomeStatementReportQuery { From = new DateOnly(2026, 1, 1), To = new DateOnly(2026, 1, 31) }, CancellationToken.None);

        Assert.Equal("100.0000", report.NetIncome);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetIncomeStatementReportQueryHandler Handler() => new(_harness.Income);
}
