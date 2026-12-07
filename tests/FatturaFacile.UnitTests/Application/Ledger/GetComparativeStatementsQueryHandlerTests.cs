// <copyright file="GetComparativeStatementsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetComparativeStatementsQueryHandlerTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task Handle_PutsTheYearNextToThePreviousYear()
    {
        var previous = new FiscalYear("FY2025", new DateOnly(2025, 1, 1), new DateOnly(2025, 12, 31));
        _harness.Ledger.FiscalYears.Items.Add(previous);
        _ = _harness.Reports.AddPair(new DateOnly(2025, 6, 1), _harness.Reports.Cash, _harness.Reports.Sales, 200m);
        _harness.SeedYear();

        var report = await Handler().Handle(new GetComparativeStatementsQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None);

        Assert.Equal((_harness.Year.Id, "FY2026", (Guid?)previous.Id, "FY2025"), (report.FiscalYearId, report.YearCode, report.PreviousFiscalYearId, report.PreviousYearCode));
        Assert.Equal(("2026-01-01", "2026-12-31", "2025-01-01", "2025-12-31"), (report.IncomeStatement.From, report.IncomeStatement.To, report.IncomeStatement.CompareFrom, report.IncomeStatement.CompareTo));
        Assert.Equal(("500.0000", "200.0000"), (report.IncomeStatement.Revenue.Total, report.IncomeStatement.Revenue.CompareTotal));
        Assert.Equal(("2026-12-31", "2025-12-31"), (report.BalanceSheet.AsOf, report.BalanceSheet.CompareAsOf));
        Assert.Equal("200.0000", report.BalanceSheet.CompareTotalAssets);
    }

    [Fact]
    public async Task Handle_WithoutAPreviousYearLeavesTheComparisonEmpty()
    {
        _harness.SeedYear();

        var report = await Handler().Handle(new GetComparativeStatementsQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None);

        Assert.Equal((null, null), (report.PreviousFiscalYearId, report.PreviousYearCode));
        Assert.Equal((null, null), (report.IncomeStatement.CompareFrom, report.BalanceSheet.CompareAsOf));
        Assert.Null(report.IncomeStatement.Revenue.CompareTotal);
    }

    [Fact]
    public async Task Handle_ThrowsForAnUnknownYear() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetComparativeStatementsQuery { FiscalYearId = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetComparativeStatementsQueryHandler Handler() => new(_harness.Calendar, _harness.Reports.Income, _harness.Reports.Balance);
}
