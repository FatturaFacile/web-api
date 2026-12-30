// <copyright file="IntercompanyStatementBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intercompany;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Intercompany;

/// <summary>Tests of the pure statement and cash flow builders.</summary>
public sealed class IntercompanyStatementBuilderTests
{
    private static readonly IntercompanyNciTotalsDto Nci = new() { NetAssets = "30.0000", Profit = "10.0000" };

    private static readonly IntercompanyAccountFigure[] Accounts =
    [
        new("1000", "Cash", "asset", 500m, 0m),
        new("1500", "Plant", "asset", 300m, -100m),
        new("2000", "Payables", "liability", -200m, 100m),
        new("3000", "Capital", "equity", -300m, 0m),
        new("4000", "Sales", "revenue", -500m, 50m),
        new("5000", "Cost of sales", "cogs", 100m, 0m),
        new("6000", "Depreciation", "expense", 100m, 0m),
        new("CONS-MINORITY", "Minority interest", "equity", 0m, -30m),
        new("CONS-MINORITY-PL", "Minority result", "expense", 0m, 10m),
        new("CONS-UPR", "Tax effect", "expense", 0m, -30m),
    ];

    [Theory]
    [InlineData("fer30", "assets,liabilities,equity")]
    [InlineData("ifrs10", "assets,equity,liabilities")]
    [InlineData("oic17", "assets,equity,liabilities")]
    [InlineData("unknown", "assets,liabilities,equity")]
    public void BalanceSheet_FollowsTheOrderOfTheStandard_AndBalances(string standard, string order)
    {
        var sheet = IntercompanyStatementBuilder.BalanceSheet(Accounts, IntercompanyStandardProfiles.For(standard), Nci, 0m);

        Assert.Equal(order.Split(','), sheet.Sections.Select(s => s.Code));
        Assert.Equal("700.0000", sheet.Totals["total_assets"]);
        Assert.Equal("100.0000", sheet.Totals["total_liabilities"]);
        Assert.Equal("600.0000", sheet.Totals["total_equity"]);
        Assert.Equal("570.0000", sheet.Totals["equity_attributable_to_owners"]);
        Assert.Equal("true", sheet.Totals["is_balanced"]);
        var equity = sheet.Sections.Single(s => string.Equals(s.Code, "equity", StringComparison.Ordinal));
        var result = equity.Lines.Single(l => string.Equals(l.AccountCode, IntercompanyStatementBuilder.ResultCode, StringComparison.Ordinal));
        Assert.Equal(("300.0000", "-30.0000", "270.0000"), (result.Standalone, result.Eliminations, result.Consolidated));
        Assert.Equal("intercompany.statements.section.equity", equity.LabelKey);
    }

    [Fact]
    public void IncomeStatement_SplitsTheMinorityResultAndTheTax()
    {
        var statement = IntercompanyStatementBuilder.IncomeStatement(Accounts, IntercompanyStandardProfiles.For("ifrs10"), Nci, "CONS-MINORITY-PL", "CONS-UPR");

        Assert.Equal(["revenue", "cogs", "operating_expenses"], statement.Sections.Select(s => s.Code));
        Assert.Equal("450.0000", statement.Totals["total_revenue"]);
        Assert.Equal("350.0000", statement.Totals["gross_profit"]);
        Assert.Equal("-30.0000", statement.Totals["income_tax"]);
        Assert.Equal("280.0000", statement.Totals["net_income"]);
        Assert.Equal("270.0000", statement.Totals["net_income_attributable_to_owners"]);
    }

    [Fact]
    public void IncomeStatement_ByNature_MergesTheCosts()
    {
        var statement = IntercompanyStatementBuilder.IncomeStatement(Accounts, IntercompanyStandardProfiles.For("oic17"), Nci, "CONS-MINORITY-PL", "CONS-UPR");

        Assert.Equal(["value_of_production", "cost_of_production"], statement.Sections.Select(s => s.Code));
        Assert.Equal("200.0000", statement.Sections[1].Total);
    }

    [Fact]
    public void CashFlow_ExplainsTheMovementFromTheOpeningRun()
    {
        var run = new ConsolidationRun(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), 1, "EUR", "f");
        IntercompanyAccountFigure[] opening =
        [
            new("1000", "Cash", "asset", 100m, 0m),
            new("3000", "Capital", "equity", -100m, 0m),
        ];
        IntercompanyAccountFigure[] closing =
        [
            new("1000", "Cash", "asset", 270m, 0m),
            new("1100", "Receivables", "asset", 40m, 0m),
            new("1500", "Plant", "asset", 90m, 0m),
            new("2500", "Loan", "liability", -100m, 0m),
            new("3000", "Capital", "equity", -100m, 0m),
            new("4000", "Sales", "revenue", -200m, 0m),
            new("6000", "Depreciation", "expense", 10m, 0m),
            new("9000", "Other", "asset", -5m, 0m),
            new("CONS-CTA", "Translation", "equity", -5m, 0m),
        ];
        var classes = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["1000"] = ReportingClasses.Cash,
            ["1100"] = ReportingClasses.Receivable,
            ["1500"] = ReportingClasses.NonCurrentAsset,
            ["2500"] = ReportingClasses.NonCurrentLiability,
            ["6000"] = ReportingClasses.NonCashExpense,
        };

        var flow = IntercompanyCashFlowBuilder.Build(run, closing, Guid.NewGuid(), opening, classes, "CONS-CTA");

        Assert.True(flow.OpeningAvailable);
        Assert.Equal(("100.0000", "270.0000"), (flow.OpeningCash, flow.ClosingCash));
        Assert.Equal("165.0000", flow.Operating);
        Assert.Equal("-100.0000", flow.Investing);
        Assert.Equal("100.0000", flow.Financing);
        Assert.Equal("5.0000", flow.FxEffect);
        Assert.Equal("170.0000", flow.NetChange);
        Assert.Equal("0.0000", flow.Unreconciled);
        Assert.Equal(["9000"], flow.UnclassifiedAccounts);
        Assert.All(flow.Lines, l => Assert.Equal("intercompany.statements.cashflow.line." + l.Code, l.LabelKey));
    }
}
