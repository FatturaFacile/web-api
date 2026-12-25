// <copyright file="BalanceSheetTables.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The notes tables that come from the statements themselves, also used when a register has nothing.</summary>
public static class BalanceSheetTables
{
    private static readonly string[] InvestmentGroups = ["invest_tangible", "invest_intangible", "invest_financial"];
    private static readonly string[] EquityGroups = ["fin_equity", "profit", "rounding"];
    private static readonly string[] ClosingColumns = ["closing_cost", "net_book_value"];

    /// <summary>The fixed assets from the balance sheet lines.</summary>
    /// <param name="bundle">The statements.</param>
    /// <param name="texts">The labels.</param>
    /// <returns>The table.</returns>
    public static JsonObject FixedAssets(StatementBundle bundle, StatutoryTexts texts)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        ArgumentNullException.ThrowIfNull(texts);
        var rows = new JsonArray();
        var total = 0m;
        foreach (var line in bundle.BalanceSheet.Leaves.Where(l => In(l, InvestmentGroups)))
        {
            var closing = bundle.Quadrature.BalanceSheetLeaves.Of(line.Code);
            total += closing;
            var row = new JsonObject { ["category_id"] = line.Code, ["category"] = texts.Line(line.Code), ["asset_type"] = line.CfGroup };
            foreach (var (column, _) in new FixedAssetMovement().Columns())
            {
                row[column] = SfMoney.Text(ClosingColumns.Contains(column, StringComparer.Ordinal) ? closing : 0m);
            }

            rows.Add(row);
        }

        return new JsonObject
        {
            ["source"] = "balance_sheet",
            ["available"] = false,
            ["fallback"] = true,
            ["rows"] = rows,
            ["totals"] = new JsonObject { ["closing_cost"] = SfMoney.Text(total), ["net_book_value"] = SfMoney.Text(total) },
        };
    }

    /// <summary>The movements of the equity.</summary>
    /// <param name="bundle">The statements.</param>
    /// <param name="texts">The labels.</param>
    /// <returns>The table.</returns>
    public static JsonObject Equity(StatementBundle bundle, StatutoryTexts texts)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        ArgumentNullException.ThrowIfNull(texts);
        var rows = new JsonArray();
        var openingTotal = 0m;
        var closingTotal = 0m;
        var equity = bundle.BalanceSheet.Leaves.Where(l => string.Equals(l.Side, "liability_equity", StringComparison.Ordinal)
            && In(l, EquityGroups));
        foreach (var line in equity)
        {
            var opening = SfMoney.Round(bundle.OpeningBalanceSheet.Of(line.Code), bundle.Scale);
            var closing = bundle.Quadrature.BalanceSheetLeaves.Of(line.Code);
            var isProfit = string.Equals(line.CfGroup, "profit", StringComparison.Ordinal);
            openingTotal += opening;
            closingTotal += closing;
            rows.Add(new JsonObject
            {
                ["line_code"] = line.Code,
                ["label"] = texts.Line(line.Code),
                ["opening"] = SfMoney.Text(opening),
                ["movements"] = SfMoney.Text(isProfit ? 0m : closing - opening),
                ["result_for_year"] = SfMoney.Text(isProfit ? closing : 0m),
                ["allocation_of_prior_result"] = SfMoney.Text(isProfit ? -opening : 0m),
                ["closing"] = SfMoney.Text(closing),
            });
        }

        return new JsonObject
        {
            ["source"] = "balance_sheet",
            ["available"] = true,
            ["rows"] = rows,
            ["totals"] = new JsonObject { ["opening"] = SfMoney.Text(openingTotal), ["closing"] = SfMoney.Text(closingTotal) },
        };
    }

    /// <summary>The maturities from the balance sheet, everything within a year.</summary>
    /// <param name="bundle">The statements.</param>
    /// <returns>The table.</returns>
    public static JsonObject Maturity(StatementBundle bundle)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        decimal Sum(params string[] groups) => bundle.BalanceSheet.Leaves
            .Where(l => In(l, groups))
            .Sum(l => bundle.Quadrature.BalanceSheetLeaves.Of(l.Code));
        static JsonObject Bucket(decimal total) => new()
        {
            ["within_1y"] = SfMoney.Text(total),
            ["between_1y_5y"] = SfMoney.Text(0m),
            ["beyond_5y"] = SfMoney.Text(0m),
            ["total"] = SfMoney.Text(total),
            ["secured"] = SfMoney.Text(0m),
        };
        return new JsonObject
        {
            ["source"] = "balance_sheet",
            ["available"] = false,
            ["fallback"] = true,
            ["basis"] = "balance_sheet",
            ["receivables"] = Bucket(Sum("wc_receivables")),
            ["payables"] = Bucket(Sum("wc_payables", "fin_debt")),
            ["payables_due_6m"] = SfMoney.Text(0m),
        };
    }

    /// <summary>The taxes of the income statement.</summary>
    /// <param name="bundle">The statements.</param>
    /// <returns>The table.</returns>
    public static JsonObject Taxes(StatementBundle bundle)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        var code = bundle.Codes.IsProfit[..^"profit".Length] + "tax";
        var current = SfMoney.Text(bundle.Quadrature.IncomeStatementTotals.Of(code));
        return new JsonObject
        {
            ["source"] = "income_statement",
            ["available"] = true,
            ["rows"] = new JsonArray(
                new JsonObject { ["kind"] = "current", ["amount"] = current },
                new JsonObject { ["kind"] = "deferred", ["amount"] = SfMoney.Text(0m) }),
            ["total"] = current,
        };
    }

    private static bool In(LineDefinition line, string[] groups) => line.CfGroup is not null && groups.Contains(line.CfGroup, StringComparer.Ordinal);
}
