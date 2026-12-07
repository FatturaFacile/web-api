// <copyright file="GetBalanceSheetReportQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetBalanceSheetReportQueryHandlerTests
{
    private readonly ReportHarness _harness = new();

    [Fact]
    public async Task Handle_BuildsTheBalanceSheetOfTheStatutoryBook()
    {
        _ = _harness.AddPair(new DateOnly(2026, 1, 15), _harness.Cash, _harness.Capital, 100m);

        var report = await Handler().Handle(new GetBalanceSheetReportQuery { AsOf = new DateOnly(2026, 12, 31), CompareAsOf = new DateOnly(2026, 6, 30) }, CancellationToken.None);

        Assert.Equal(("statutory", "100.0000", "100.0000"), (report.Ledger, report.TotalAssets, report.CompareTotalAssets));
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetBalanceSheetReportQueryHandler Handler() => new(_harness.Balance);
}
