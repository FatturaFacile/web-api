// <copyright file="GroupStatementBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>
/// Derives the statements from the final balances by group account (debit minus credit). The cash flow takes the change of the balance sheet accounts
/// from the opening balances; what the classes do not explain is shown as exchange rate effect and other movements.
/// </summary>
public static class GroupStatementBuilder
{
    private const string Line = "line";
    private const string Subtotal = "subtotal";
    private const string Total = "total";

    private static readonly string[] AssetSections = ["cash", "receivables", "inventory", "fixed_assets", "intangibles", "investments", "other_assets"];
    private static readonly string[] LiabilitySections = ["payables", "loans", "tax_liabilities", "provisions", "other_liabilities"];
    private static readonly string[] IncomeSections = ["revenue", "cost_of_sales", "operating_costs", "financial", "taxes"];

    private static readonly (string Key, string[] Accounts)[] Components =
    [
        ("share_capital", [GroupAccounts.ShareCapital]),
        ("reserves", [GroupAccounts.Reserves, GroupAccounts.Dividends]),
        ("retained", [GroupAccounts.RetainedEarnings]),
        ("cta", [GroupAccounts.Cta]),
        ("consolidation_reserve", [GroupAccounts.ConsolidationReserve]),
        ("nci", [GroupAccounts.NciEquity]),
    ];

    /// <summary>Builds the statements.</summary>
    /// <param name="final">The final balances.</param>
    /// <param name="opening">The opening balances; empty when the packages give none.</param>
    /// <param name="natures">The nature of the accounts outside the chart.</param>
    /// <returns>The statements.</returns>
    public static StatementsDto Build(IReadOnlyDictionary<string, decimal> final, IReadOnlyDictionary<string, decimal> opening, IReadOnlyDictionary<string, string> natures)
    {
        ArgumentNullException.ThrowIfNull(final);
        ArgumentNullException.ThrowIfNull(opening);
        ArgumentNullException.ThrowIfNull(natures);
        var books = new Books(final, natures);
        var (income, netIncome, nci) = Income(books);
        var group = netIncome - nci;
        return new StatementsDto(
            BalanceSheet(books, group),
            income,
            CashFlow(books, opening, netIncome),
            EquityChanges(final, opening, group, nci));
    }

    private static (IncomeStatementDto Statement, decimal NetIncome, decimal Nci) Income(Books books)
    {
        List<StatementRowDto> rows = [];
        var netIncome = IncomeSections.Sum(s => Section(rows, books, s, credit: true));
        var nci = books.Final.GetValueOrDefault(GroupAccounts.NciResultAllocation);
        var group = netIncome - nci;
        rows.Add(Row("net_income", "CONS.ROW.NET_INCOME", Total, netIncome));
        rows.Add(Row("nci_result", "CONS.ROW.NCI_RESULT", Line, nci, 1, GroupAccounts.NciResultAllocation));
        rows.Add(Row("net_income_group", "CONS.ROW.NET_INCOME_GROUP", Total, group));
        return (new IncomeStatementDto(rows, GroupMath.Text(netIncome), GroupMath.Text(nci), GroupMath.Text(group)), netIncome, nci);
    }

    private static BalanceSheetDto BalanceSheet(Books books, decimal groupResult)
    {
        List<StatementRowDto> rows = [];
        var assets = AssetSections.Sum(s => Section(rows, books, s, credit: false));
        rows.Add(Row("total_assets", "CONS.ROW.TOTAL_ASSETS", Total, assets));
        var liabilities = LiabilitySections.Sum(s => Section(rows, books, s, credit: true));
        rows.Add(Row("total_liabilities", "CONS.ROW.TOTAL_LIABILITIES", Total, liabilities));
        var equity = Section(rows, books, "equity", credit: true);
        rows.Add(Row("result_group", "CONS.ROW.RESULT_GROUP", Line, groupResult, 1));
        equity += groupResult + Section(rows, books, "nci", credit: true);
        rows.Add(Row("total_equity", "CONS.ROW.TOTAL_EQUITY", Total, equity));
        var other = liabilities + equity;
        rows.Add(Row("total_liabilities_equity", "CONS.ROW.TOTAL_LIABILITIES_EQUITY", Total, other));
        return new BalanceSheetDto(rows, GroupMath.Text(assets), GroupMath.Text(other), assets == other);
    }

    private static decimal Section(List<StatementRowDto> rows, Books books, string name, bool credit)
    {
        // Adds the header and the accounts, and returns the subtotal: assets as debit, everything else as credit.
        List<(string Code, decimal Balance, string? LabelKey)> accounts =
        [
            .. books.Final
                .Where(a => a.Value != 0m)
                .Select(a => (Code: a.Key, Balance: a.Value, Description: books.Describe(a.Key)))
                .Where(a => string.Equals(a.Description.Section, name, StringComparison.Ordinal))
                .OrderBy(a => a.Code, StringComparer.Ordinal)
                .Select(a => (a.Code, a.Balance, a.Description.LabelKey)),
        ];
        if (accounts.Count == 0)
        {
            return 0m;
        }

        var subtotal = accounts.Sum(a => credit ? -a.Balance : a.Balance);
        rows.Add(Row("section_" + name, "CONS.ROW.SECTION_" + name.ToUpperInvariant(), Subtotal, subtotal));
        rows.AddRange(accounts.Select(a => Row("account_" + a.Code, a.LabelKey, Line, credit ? -a.Balance : a.Balance, 1, a.Code) with
        {
            Label = a.LabelKey is null ? a.Code : null,
        }));
        return subtotal;
    }

    private static bool IsResult(string nature) =>
        string.Equals(nature, "revenue", StringComparison.Ordinal) || string.Equals(nature, "expense", StringComparison.Ordinal);

    private static bool IsInvesting(GroupAccountDescription description) =>
        string.Equals(description.CashFlowClass, "investing", StringComparison.Ordinal)

        // The accumulated depreciation and amortization reduce the carrying value of investments.
        || (string.Equals(description.CashFlowClass, "non_cash", StringComparison.Ordinal) && string.Equals(description.Nature, "asset", StringComparison.Ordinal));

    private static CashFlowDto CashFlow(Books books, IReadOnlyDictionary<string, decimal> opening, decimal netIncome)
    {
        var closing = books.Final.GetValueOrDefault(GroupAccounts.Cash);
        if (opening.Count == 0)
        {
            return new CashFlowDto
            {
                Available = false,
                ReasonKey = "CONS.ERR.CASH_FLOW_NO_OPENING",
                OpeningCash = GroupMath.Text(0m),
                ClosingCash = GroupMath.Text(closing),
                NetChange = GroupMath.Text(0m),
            };
        }

        var start = opening.GetValueOrDefault(GroupAccounts.Cash);
        var netChange = closing - start;
        var nonCash = books.Final.GetValueOrDefault(GroupAccounts.Depreciation)
            + books.Final.GetValueOrDefault(GroupAccounts.GoodwillAmortization)
            + books.Final.GetValueOrDefault(GroupAccounts.GoodwillImpairment);
        var working = 0m;
        var investing = -nonCash;
        var financing = 0m;
        foreach (var code in books.Final.Keys.Union(opening.Keys, StringComparer.Ordinal))
        {
            var description = books.Describe(code);
            if (IsResult(description.Nature) || string.Equals(code, GroupAccounts.Cash, StringComparison.Ordinal))
            {
                continue;
            }

            var delta = books.Final.GetValueOrDefault(code) - opening.GetValueOrDefault(code);
            if (string.Equals(description.CashFlowClass, "operating", StringComparison.Ordinal))
            {
                working -= delta;
            }
            else if (string.Equals(description.CashFlowClass, "financing", StringComparison.Ordinal))
            {
                financing -= delta;
            }
            else if (IsInvesting(description))
            {
                investing -= delta;
            }
        }

        var operating = netIncome + nonCash + working;
        return new CashFlowDto
        {
            Available = true,
            Rows =
            [
                Row("net_income", "CONS.ROW.CF_NET_INCOME", Line, netIncome, 1),
                Row("non_cash", "CONS.ROW.CF_NON_CASH", Line, nonCash, 1),
                Row("working_capital", "CONS.ROW.CF_WORKING_CAPITAL", Line, working, 1),
                Row("operating", "CONS.ROW.CF_OPERATING", Subtotal, operating),
                Row("investing", "CONS.ROW.CF_INVESTING", Subtotal, investing),
                Row("financing", "CONS.ROW.CF_FINANCING", Subtotal, financing),
                Row("fx_other", "CONS.ROW.CF_FX_OTHER", Subtotal, netChange - operating - investing - financing),
                Row("net_change", "CONS.ROW.CF_NET_CHANGE", Total, netChange),
                Row("opening_cash", "CONS.ROW.CF_OPENING_CASH", Line, start),
                Row("closing_cash", "CONS.ROW.CF_CLOSING_CASH", Total, closing),
            ],
            OpeningCash = GroupMath.Text(start),
            ClosingCash = GroupMath.Text(closing),
            NetChange = GroupMath.Text(netChange),
        };
    }

    private static EquityChangesDto EquityChanges(IReadOnlyDictionary<string, decimal> final, IReadOnlyDictionary<string, decimal> opening, decimal groupResult, decimal nci)
    {
        var keys = Components.Select(c => c.Key).ToList();
        var start = Components.ToDictionary(c => c.Key, c => -c.Accounts.Sum(a => opening.GetValueOrDefault(a)), StringComparer.Ordinal);
        var end = Components.ToDictionary(c => c.Key, c => -c.Accounts.Sum(a => final.GetValueOrDefault(a)), StringComparer.Ordinal);

        // The result of the period is carried by the retained earnings; the part of the minority is already in the minority interests.
        end["retained"] += groupResult;
        var result = keys.ToDictionary(k => k, _ => 0m, StringComparer.Ordinal);
        result["retained"] = groupResult;
        result["nci"] = nci;
        var cta = keys.ToDictionary(k => k, _ => 0m, StringComparer.Ordinal);
        cta["cta"] = end["cta"] - start["cta"];
        var other = keys.ToDictionary(k => k, k => end[k] - start[k] - result[k] - cta[k], StringComparer.Ordinal);
        return new EquityChangesDto(
            [.. keys.Select(k => new EquityColumnDto(k, "CONS.COL.EQ_" + k.ToUpperInvariant()))],
            [
                Movement("opening", "CONS.ROW.EQ_OPENING", start),
                Movement("result", "CONS.ROW.EQ_RESULT", result),
                Movement("cta", "CONS.ROW.EQ_CTA", cta),
                Movement("other", "CONS.ROW.EQ_OTHER", other),
                Movement("closing", "CONS.ROW.EQ_CLOSING", end),
            ]);
    }

    private static EquityRowDto Movement(string key, string labelKey, Dictionary<string, decimal> cells) =>
        new(key, labelKey, cells.ToDictionary(c => c.Key, c => GroupMath.Text(c.Value), StringComparer.Ordinal), GroupMath.Text(cells.Values.Sum()));

    private static StatementRowDto Row(string key, string? labelKey, string kind, decimal amount, int level = 0, string? account = null) =>
        new() { Key = key, LabelKey = labelKey, Kind = kind, Amount = GroupMath.Text(amount), Level = level, AccountCode = account };

    private sealed record Books(IReadOnlyDictionary<string, decimal> Final, IReadOnlyDictionary<string, string> Natures)
    {
        public GroupAccountDescription Describe(string code) => GroupAccountDescriber.Describe(code, Natures.GetValueOrDefault(code));
    }
}
