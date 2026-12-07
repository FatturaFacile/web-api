// <copyright file="ConsolidatedStatementServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidatedStatementServiceTests
{
    private readonly ConsolidationHarness _harness = new();
    private readonly InMemoryRepository<StatementScheme> _schemes = new();
    private readonly InMemoryRepository<StatementSchemeRow> _rows = new();
    private readonly ConsolidationRun _run;

    public ConsolidatedStatementServiceTests()
    {
        _run = _harness.AddRun(_harness.AddGroup());
        _ = _harness.AddRunBalance(_run, _harness.Parent, "1000", "asset", 100m);
        _ = _harness.AddRunBalance(_run, _harness.Parent, "3000", "equity", -60m);
        _ = _harness.AddRunBalance(_run, _harness.Subsidiary, "4000", "revenue", -50m);
        _ = _harness.AddRunBalance(_run, _harness.Subsidiary, "6000", "expense", 10m);
    }

    [Fact]
    public async Task TrialBalanceAsync_ListsTheAccountsOfTheGroupChartInTwoColumns()
    {
        var report = await Service().TrialBalanceAsync(_run.Id, CancellationToken.None);

        Assert.Equal((2, "2026-01-01", "2026-01-31", "EUR", "EUR", true), (report.Columns, report.From, report.To, report.Currency, report.PresentationCurrency, report.IsBalanced));
        Assert.Equal(["1000", "3000", "4000", "6000"], report.Rows.Select(r => r.AccountCode));
        Assert.Equal(("110.0000", "110.0000"), (report.Totals.BalanceDebit, report.Totals.BalanceCredit));
        Assert.Null(report.PresentationRate);
        Assert.Null(report.Comparison);
        Assert.Null(report.Totals.Debit);
    }

    [Fact]
    public async Task IncomeStatementAsync_ShowsRevenueExpensesAndNetIncome()
    {
        var report = await Service().IncomeStatementAsync(_run.Id, CancellationToken.None);

        Assert.Equal(("2026-01-01", "2026-01-31", "EUR"), (report.From, report.To, report.Currency));
        Assert.Equal("50.0000", report.Revenue.Total);
        Assert.Equal("10.0000", report.Expenses.Total);
        Assert.Equal(("50.0000", "40.0000"), (report.GrossProfit, report.NetIncome));
    }

    [Fact]
    public async Task BalanceSheetAsync_BalancesWithTheAdjustmentsOfTheRun()
    {
        _ = _harness.AddRunAdjustment(_run, 10m);

        var report = await Service().BalanceSheetAsync(_run.Id, CancellationToken.None);

        Assert.Equal("2026-01-31", report.AsOf);
        Assert.Equal(("100.0000", "70.0000", "30.0000", "100.0000", "100.0000", true), (report.TotalAssets, report.Equity.Total, report.CurrentResult, report.TotalAssets, report.TotalLiabilitiesAndEquity, report.IsBalanced));
    }

    [Fact]
    public async Task ReclassifiedAsync_LaysAnIncomeStatementSchemeOutOverTheYearToDate()
    {
        var scheme = AddScheme(StatementSchemeRules.IncomeStatement);
        AddRow(scheme, 2, new StatementRowDefinition("NET", "Net", StatementSchemeRules.Subtotal, null, [], [new StatementFormulaOperand("REV", null), new StatementFormulaOperand("EXP", null)]));
        AddRow(scheme, 0, new StatementRowDefinition("REV", "Revenue", StatementSchemeRules.Accounts, null, ["4"], []));
        AddRow(scheme, 1, new StatementRowDefinition("EXP", "Expenses", StatementSchemeRules.Accounts, null, ["6"], []));

        var report = await Service().ReclassifiedAsync(_run.Id, scheme.Id, CancellationToken.None);

        Assert.Equal((_run.Id, scheme.Id, "Scheme", StatementSchemeRules.IncomeStatement), (report.RunId, report.SchemeId, report.SchemeName, report.StatementType));
        Assert.Equal(("2026-01-01", "2026-01-31", "EUR"), (report.From, report.To, report.Currency));
        Assert.Equal(["REV", "EXP", "NET"], report.Rows.Select(r => r.Code));
        Assert.Equal(["50.0000", "-10.0000", "40.0000"], report.Rows.Select(r => r.Amount));
    }

    [Fact]
    public async Task ReclassifiedAsync_LaysABalanceSheetSchemeOutFromTheBeginning()
    {
        var scheme = AddScheme(StatementSchemeRules.BalanceSheet);
        AddRow(scheme, 0, new StatementRowDefinition("AST", "Assets", StatementSchemeRules.Accounts, null, ["1"], []));

        var report = await Service().ReclassifiedAsync(_run.Id, scheme.Id, CancellationToken.None);

        Assert.Null(report.From);
        Assert.Equal("2026-01-31", report.To);
        Assert.Equal("100.0000", Assert.Single(report.Rows).Amount);
    }

    [Fact]
    public async Task ReclassifiedAsync_FailsForAnUnknownSchemeOrRun()
    {
        var scheme = AddScheme(StatementSchemeRules.IncomeStatement);

        var missingScheme = await Assert.ThrowsAsync<EntityNotFoundException>(() => Service().ReclassifiedAsync(_run.Id, Guid.NewGuid(), CancellationToken.None));
        var missingRun = await Assert.ThrowsAsync<EntityNotFoundException>(() => Service().ReclassifiedAsync(Guid.NewGuid(), scheme.Id, CancellationToken.None));

        Assert.Equal(LedgerErrors.StatementSchemeNotFound, missingScheme.Code);
        Assert.Equal(ConsolidationErrors.RunNotFound, missingRun.Code);
    }

    [Fact]
    public async Task Statements_FailForAnUnknownRun()
    {
        var service = Service();

        var trial = await Assert.ThrowsAsync<EntityNotFoundException>(() => service.TrialBalanceAsync(Guid.NewGuid(), CancellationToken.None));
        var income = await Assert.ThrowsAsync<EntityNotFoundException>(() => service.IncomeStatementAsync(Guid.NewGuid(), CancellationToken.None));
        var sheet = await Assert.ThrowsAsync<EntityNotFoundException>(() => service.BalanceSheetAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.All(new[] { trial, income, sheet }, e => Assert.Equal(ConsolidationErrors.RunNotFound, e.Code));
    }

    private StatementScheme AddScheme(string type)
    {
        var scheme = new StatementScheme("Scheme", type, description: null);
        _schemes.Items.Add(scheme);
        return scheme;
    }

    private void AddRow(StatementScheme scheme, int order, StatementRowDefinition definition) =>
        _rows.Items.Add(new StatementSchemeRow(scheme.Id, order, definition));

    private ConsolidatedStatementService Service() => new(_harness.RunStore, _schemes, _rows);
}
