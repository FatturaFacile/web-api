// <copyright file="GetPeriodTrialBalanceQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetPeriodTrialBalanceQueryHandlerTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task Handle_BuildsTheTrialBalanceOfThePeriod()
    {
        _harness.SeedYear();

        var report = await Handler().Handle(new GetPeriodTrialBalanceQuery { FiscalPeriodId = _harness.Period(1).Id }, CancellationToken.None);

        Assert.Equal(("2026-01-01", "2026-01-31"), (report.From, report.To));
        Assert.Equal(("1000.0000", "1000.0000"), (report.Rows.Single(r => string.Equals(r.AccountCode, "1100", StringComparison.Ordinal)).BalanceDebit, report.Rows.Single(r => string.Equals(r.AccountCode, "3000", StringComparison.Ordinal)).BalanceCredit));
        Assert.True(report.IsBalanced);
    }

    [Fact]
    public async Task Handle_ThrowsForAnUnknownPeriod() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetPeriodTrialBalanceQuery { FiscalPeriodId = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetPeriodTrialBalanceQueryHandler Handler() => new(_harness.Calendar, _harness.Reports.Trial);
}
