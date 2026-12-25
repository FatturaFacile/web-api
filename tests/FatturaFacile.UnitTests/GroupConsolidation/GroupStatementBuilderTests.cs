// <copyright file="GroupStatementBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GroupConsolidation;

namespace FatturaFacile.UnitTests.GroupConsolidation;

/// <summary>Tests of the consolidated statements.</summary>
public sealed class GroupStatementBuilderTests
{
    private static readonly string[] Sections = ["operating", "investing", "financing", "fx_other"];

    private static readonly Dictionary<string, decimal> Final = new(StringComparer.Ordinal)
    {
        ["1000"] = 150m,
        ["1400"] = 100m,
        ["1410"] = -10m,
        ["2000"] = -30m,
        ["3000"] = -150m,
        ["4000"] = -100m,
        ["5100"] = 10m,
        ["5900"] = -5m,
        ["9999"] = 0m,
        ["X1"] = 35m,
    };

    /// <summary>The statements balance and follow the signs of their sections.</summary>
    [Fact]
    public void Build_Balances()
    {
        var statements = GroupStatementBuilder.Build(Final, new Dictionary<string, decimal>(StringComparer.Ordinal), new Dictionary<string, string>(StringComparer.Ordinal));

        Assert.Equal("90.0000", statements.IncomeStatement.NetIncome);
        Assert.Equal("-5.0000", statements.IncomeStatement.NetIncomeNci);
        Assert.Equal("95.0000", statements.IncomeStatement.NetIncomeGroup);
        Assert.Equal("275.0000", statements.BalanceSheet.TotalAssets);
        Assert.Contains(statements.BalanceSheet.Rows, r => string.Equals(r.Key, "account_X1", StringComparison.Ordinal) && string.Equals(r.Label, "X1", StringComparison.Ordinal));
        Assert.DoesNotContain(statements.BalanceSheet.Rows, r => string.Equals(r.Key, "account_9999", StringComparison.Ordinal));
        Assert.False(statements.CashFlow.Available);
        Assert.Equal("CONS.ERR.CASH_FLOW_NO_OPENING", statements.CashFlow.ReasonKey);
        Assert.Equal("150.0000", statements.CashFlow.ClosingCash);
    }

    /// <summary>The indirect cash flow explains the change of the cash.</summary>
    [Fact]
    public void Build_ExplainsTheCash()
    {
        var opening = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["1000"] = 50m, ["1400"] = 80m, ["3000"] = -130m };

        var flow = GroupStatementBuilder.Build(Final, opening, new Dictionary<string, string>(StringComparer.Ordinal)).CashFlow;

        Assert.True(flow.Available);
        Assert.Equal("100.0000", flow.NetChange);
        Assert.Equal("10.0000", flow.Rows.Single(r => string.Equals(r.Key, "non_cash", StringComparison.Ordinal)).Amount);
        Assert.Equal("-20.0000", flow.Rows.Single(r => string.Equals(r.Key, "investing", StringComparison.Ordinal)).Amount);
        var explained = flow.Rows.Where(r => Sections.Contains(r.Key, StringComparer.Ordinal)).Sum(r => decimal.Parse(r.Amount, System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(100m, explained);
    }

    /// <summary>An account outside the chart is placed by its nature.</summary>
    /// <param name="nature">The nature.</param>
    /// <param name="section">The expected section.</param>
    [Theory]
    [InlineData("asset", "other_assets")]
    [InlineData("liability", "other_liabilities")]
    [InlineData("equity", "equity")]
    [InlineData("revenue", "revenue")]
    [InlineData("expense", "operating_costs")]
    [InlineData(null, "other_assets")]
    public void Describe_UsesTheNature(string? nature, string section) => Assert.Equal(section, GroupAccountDescriber.Describe("Z9", nature).Section);
}
