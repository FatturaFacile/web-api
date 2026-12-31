// <copyright file="IntercompanyStatementBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Builds the consolidated balance sheet and income statement from the consolidated accounts of a run. The non-controlling result
/// is booked as an expense by the consolidation engine: the balance sheet keeps it that way (the result line is the owners' one, the
/// share of the others sits in the minority interest account), the income statement shows it as a split of the net income.
/// </summary>
public static class IntercompanyStatementBuilder
{
    /// <summary>The account code of the result line of the balance sheet.</summary>
    public const string ResultCode = "CONS-RESULT";

    private static readonly string[] AssetTypes = [LedgerAccountTypes.Asset, LedgerAccountTypes.Wip];

    /// <summary>Builds the balance sheet.</summary>
    /// <param name="accounts">The consolidated accounts.</param>
    /// <param name="presentation">The presentation of the standard.</param>
    /// <param name="nci">The non-controlling interests.</param>
    /// <param name="translationReserve">The translation reserve.</param>
    /// <returns>The balance sheet.</returns>
    public static IntercompanyStatementDto BalanceSheet(IReadOnlyList<IntercompanyAccountFigure> accounts, IntercompanyPresentationDto presentation, IntercompanyNciTotalsDto nci, decimal translationReserve)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(presentation);
        ArgumentNullException.ThrowIfNull(nci);
        var assets = Section("assets", Lines(accounts, AssetTypes, 1m));
        var liabilities = Section("liabilities", Lines(accounts, [LedgerAccountTypes.Liability], -1m));
        var income = accounts.Where(IsIncome).ToList();
        var result = new Line(ResultCode, "Result of the period", -income.Sum(a => a.Aggregated), -income.Sum(a => a.Adjustments));
        var equity = Section("equity", [.. Lines(accounts, [LedgerAccountTypes.Equity], -1m), result]);
        var sections = new Dictionary<string, Block>(StringComparer.Ordinal) { ["assets"] = assets, ["liabilities"] = liabilities, ["equity"] = equity };
        var minority = decimal.Parse(nci.NetAssets, CultureInfo.InvariantCulture);
        var liabilitiesAndEquity = liabilities.Total + equity.Total;
        return new IntercompanyStatementDto
        {
            Sections = [.. presentation.BalanceSheetOrder.Select(code => sections[code].ToDto())],
            Totals = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["total_assets"] = IntercompanyNumbers.Amount(assets.Total),
                ["total_liabilities"] = IntercompanyNumbers.Amount(liabilities.Total),
                ["total_equity"] = IntercompanyNumbers.Amount(equity.Total),
                ["translation_reserve"] = IntercompanyNumbers.Amount(translationReserve),
                ["non_controlling_interests"] = nci.NetAssets,
                ["equity_attributable_to_owners"] = IntercompanyNumbers.Amount(equity.Total - minority),
                ["total_liabilities_and_equity"] = IntercompanyNumbers.Amount(liabilitiesAndEquity),
                ["is_balanced"] = decimal.Round(assets.Total - liabilitiesAndEquity, 2, MidpointRounding.AwayFromZero) == 0m ? "true" : "false",
            },
        };
    }

    /// <summary>Builds the income statement.</summary>
    /// <param name="accounts">The consolidated accounts.</param>
    /// <param name="presentation">The presentation of the standard.</param>
    /// <param name="nci">The non-controlling interests.</param>
    /// <param name="minorityResultCode">The account of the non-controlling result.</param>
    /// <param name="taxCode">The account of the tax effect of the consolidation.</param>
    /// <returns>The income statement.</returns>
    public static IntercompanyStatementDto IncomeStatement(IReadOnlyList<IntercompanyAccountFigure> accounts, IntercompanyPresentationDto presentation, IntercompanyNciTotalsDto nci, string minorityResultCode, string taxCode)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(presentation);
        ArgumentNullException.ThrowIfNull(nci);
        var shown = accounts.Where(a => !IsExpense(a, minorityResultCode) && !IsExpense(a, taxCode)).ToList();
        var revenue = Lines(shown, [LedgerAccountTypes.Revenue], -1m);
        var cogs = Lines(shown, [LedgerAccountTypes.Cogs], 1m);
        var expenses = Lines(shown, [LedgerAccountTypes.Expense], 1m);
        IReadOnlyList<Block> blocks = string.Equals(presentation.IncomeLayout, IntercompanyStandardProfiles.Nature, StringComparison.Ordinal)
            ? [Section("value_of_production", revenue), Section("cost_of_production", [.. cogs, .. expenses])]
            : [Section("revenue", revenue), Section("cogs", cogs), Section("operating_expenses", expenses)];
        var tax = accounts.Where(a => IsExpense(a, taxCode)).Sum(a => a.Net);
        var totalRevenue = revenue.Sum(l => l.Consolidated);
        var gross = totalRevenue - cogs.Sum(l => l.Consolidated);
        var net = gross - expenses.Sum(l => l.Consolidated) - tax;
        var minority = decimal.Parse(nci.Profit, CultureInfo.InvariantCulture);
        return new IntercompanyStatementDto
        {
            Sections = [.. blocks.Select(b => b.ToDto())],
            Totals = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["total_revenue"] = IntercompanyNumbers.Amount(totalRevenue),
                ["gross_profit"] = IntercompanyNumbers.Amount(gross),
                ["income_tax"] = IntercompanyNumbers.Amount(tax),
                ["net_income"] = IntercompanyNumbers.Amount(net),
                ["net_income_attributable_to_non_controlling_interests"] = nci.Profit,
                ["net_income_attributable_to_owners"] = IntercompanyNumbers.Amount(net - minority),
            },
        };
    }

    private static bool IsIncome(IntercompanyAccountFigure account) => LedgerBalanceReader.IncomeTypes.Contains(account.Type, StringComparer.Ordinal);

    private static bool IsExpense(IntercompanyAccountFigure account, string code) =>
        string.Equals(account.Code, code, StringComparison.Ordinal) && string.Equals(account.Type, LedgerAccountTypes.Expense, StringComparison.Ordinal);

    private static List<Line> Lines(IReadOnlyList<IntercompanyAccountFigure> accounts, IReadOnlyList<string> types, decimal sign) =>
        [.. accounts.Where(a => types.Contains(a.Type, StringComparer.Ordinal)).Select(a => new Line(a.Code, a.Name, sign * a.Aggregated, sign * a.Adjustments))];

    private static Block Section(string code, IReadOnlyList<Line> lines) => new(code, lines);

    private sealed record Line(string Code, string Name, decimal Standalone, decimal Eliminations)
    {
        public decimal Consolidated => Standalone + Eliminations;
    }

    private sealed record Block(string Code, IReadOnlyList<Line> Rows)
    {
        public decimal Total => Rows.Sum(l => l.Consolidated);

        public IntercompanyStatementSectionDto ToDto() => new()
        {
            Code = Code,
            LabelKey = "intercompany.statements.section." + Code,
            Lines =
            [
                .. Rows.Select(l => new IntercompanyStatementLineDto
                {
                    AccountCode = l.Code,
                    AccountName = l.Name,
                    Standalone = IntercompanyNumbers.Amount(l.Standalone),
                    Eliminations = IntercompanyNumbers.Amount(l.Eliminations),
                    Consolidated = IntercompanyNumbers.Amount(l.Consolidated),
                }),
            ],
            Total = IntercompanyNumbers.Amount(Total),
            TotalStandalone = IntercompanyNumbers.Amount(Rows.Sum(l => l.Standalone)),
            TotalEliminations = IntercompanyNumbers.Amount(Rows.Sum(l => l.Eliminations)),
        };
    }
}
