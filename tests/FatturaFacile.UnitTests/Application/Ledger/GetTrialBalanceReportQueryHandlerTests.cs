// <copyright file="GetTrialBalanceReportQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetTrialBalanceReportQueryHandlerTests
{
    private readonly ReportHarness _harness = new();

    [Fact]
    public async Task Handle_BuildsTheTrialBalance()
    {
        _ = _harness.AddPair(new DateOnly(2026, 1, 15), _harness.Cash, _harness.Sales, 100m);

        var report = await Handler().Handle(new GetTrialBalanceReportQuery { From = new DateOnly(2026, 1, 1), To = new DateOnly(2026, 1, 31) }, CancellationToken.None);

        Assert.Equal(["1100", "4000"], report.Rows.Select(r => r.AccountCode));
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetTrialBalanceReportQueryHandler Handler() => new(_harness.Trial);
}
