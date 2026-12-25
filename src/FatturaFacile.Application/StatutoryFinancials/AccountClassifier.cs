// <copyright file="AccountClassifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Sends every account balance to a line of the statements.</summary>
public static class AccountClassifier
{
    private static readonly Dictionary<string, (string Line, string? Alternative)> ItalianClasses = new(StringComparer.Ordinal)
    {
        ["cash"] = ("it.bs.c.iv.1", "it.bs.deb.4"),
        ["receivable"] = ("it.bs.c.ii.1", "it.bs.deb.6"),
        ["inventory"] = ("it.bs.c.i", null),
        ["other_current_asset"] = ("it.bs.c.ii.5quater", "it.bs.deb.14"),
        ["non_current_asset"] = ("it.bs.b.ii.4", null),
        ["current_liability"] = ("it.bs.deb.14", "it.bs.c.ii.5quater"),
        ["non_current_liability"] = ("it.bs.deb.4", null),
        ["equity"] = ("it.bs.pn.vi", null),
    };

    private static readonly Dictionary<string, (string Line, string? Alternative)> SwissClasses = new(StringComparer.Ordinal)
    {
        ["cash"] = ("ch.bs.cash", "ch.bs.st_debt"),
        ["receivable"] = ("ch.bs.trade_rec", "ch.bs.other_st_pay"),
        ["inventory"] = ("ch.bs.inventory", null),
        ["other_current_asset"] = ("ch.bs.other_rec", "ch.bs.other_st_pay"),
        ["non_current_asset"] = ("ch.bs.tangible", null),
        ["current_liability"] = ("ch.bs.other_st_pay", "ch.bs.other_rec"),
        ["non_current_liability"] = ("ch.bs.lt_debt", null),
        ["equity"] = ("ch.bs.vol_res", null),
    };

    private static readonly Dictionary<string, (string Line, string? Alternative)> ItalianTypes = new(StringComparer.Ordinal)
    {
        [LedgerAccountTypes.Asset] = ("it.bs.c.ii.5quater", "it.bs.deb.14"),
        [LedgerAccountTypes.Wip] = ("it.bs.c.i", null),
        [LedgerAccountTypes.Liability] = ("it.bs.deb.14", "it.bs.c.ii.5quater"),
        [LedgerAccountTypes.Equity] = ("it.bs.pn.vi", null),
        [LedgerAccountTypes.Revenue] = ("it.is.a.5", null),
        [LedgerAccountTypes.Cogs] = ("it.is.b.6", null),
        [LedgerAccountTypes.Expense] = ("it.is.b.14", null),
    };

    private static readonly Dictionary<string, (string Line, string? Alternative)> SwissTypes = new(StringComparer.Ordinal)
    {
        [LedgerAccountTypes.Asset] = ("ch.bs.other_rec", "ch.bs.other_st_pay"),
        [LedgerAccountTypes.Wip] = ("ch.bs.inventory", null),
        [LedgerAccountTypes.Liability] = ("ch.bs.other_st_pay", "ch.bs.other_rec"),
        [LedgerAccountTypes.Equity] = ("ch.bs.vol_res", null),
        [LedgerAccountTypes.Revenue] = ("ch.is.tc.rev", null),
        [LedgerAccountTypes.Cogs] = ("ch.is.tc.material", null),
        [LedgerAccountTypes.Expense] = ("ch.is.tc.other_opex", null),
    };

    private static readonly string[] SidedReconciliations = ["customer", "supplier", "bank"];
    private static readonly string[] DebitSides = ["asset", "cost"];

    /// <summary>Classifies the balances of a year.</summary>
    /// <param name="standard">The accounting standard.</param>
    /// <param name="rows">The balance sheet balances and the income statement movements.</param>
    /// <returns>The amounts by line with the accounts behind them.</returns>
    public static ClassificationResult Classify(string standard, IEnumerable<StatutoryAccountBalance> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var context = new ClassificationContext(standard);
        var result = new ClassificationResult();
        foreach (var row in rows.Where(r => r.Debit != r.Credit))
        {
            context.Place(row, result);
        }

        return result;
    }

    /// <summary>Gets the cash flow group of an account.</summary>
    /// <param name="standard">The accounting standard.</param>
    /// <param name="row">The account.</param>
    /// <returns>The group, "revenue", or <see langword="null"/>.</returns>
    public static string? GroupOf(string standard, StatutoryAccountBalance row)
    {
        ArgumentNullException.ThrowIfNull(row);
        var family = StatutoryStandards.For(standard).Jurisdiction;
        var definitions = AllDefinitions(family);
        var (line, _, _) = Rule(family, row, definitions);
        return definitions.TryGetValue(line, out var definition) ? Group(definition) : null;
    }

    private static string? Group(LineDefinition definition) =>
        definition.CfGroup ?? (string.Equals(definition.Side, "revenue", StringComparison.Ordinal) ? "revenue" : null);

    private static Dictionary<string, LineDefinition> AllDefinitions(string family)
    {
        var definitions = new Dictionary<string, LineDefinition>(StatutoryReferenceData.Definitions(family, "balance_sheet"), StringComparer.Ordinal);
        foreach (var pair in StatutoryReferenceData.Definitions(family, "income_statement", "total_cost"))
        {
            _ = definitions.TryAdd(pair.Key, pair.Value);
        }

        return definitions;
    }

    private static (string Line, string? Alternative, bool IsFallback) Rule(
        string family,
        StatutoryAccountBalance row,
        IReadOnlyDictionary<string, LineDefinition> definitions)
    {
        string? Known(string? code) => code is not null && definitions.ContainsKey(code) ? code : null;
        var italian = string.Equals(family, "IT", StringComparison.Ordinal);
        var classes = italian ? ItalianClasses : SwissClasses;
        if (!string.IsNullOrEmpty(row.StatutoryCode))
        {
            var parts = row.StatutoryCode.Split('|', 2);
            if (Known(parts[0]) is { } own)
            {
                return (own, Known(parts.Length > 1 ? parts[1] : null), false);
            }
        }

        var mapping = StatutoryReferenceData.Mappings.FirstOrDefault(m => string.Equals(m.Family, family, StringComparison.Ordinal)
            && row.Code.StartsWith(m.CodePrefix, StringComparison.Ordinal)
            && definitions.ContainsKey(m.LineCode));
        if (mapping is not null)
        {
            // Receivable, payable and bank accounts change side at year-end even when the rule names one line only.
            var alternative = mapping.AltLineCode
                ?? (SidedReconciliations.Contains(row.ReconciliationType, StringComparer.Ordinal) ? classes.GetValueOrDefault(row.ReportingClass ?? string.Empty).Alternative : null);
            return (mapping.LineCode, Known(alternative), false);
        }

        var types = italian ? ItalianTypes : SwissTypes;
        if (!LedgerBalanceTypes.IsBalanceSheet(row.Type) || !classes.TryGetValue(row.ReportingClass ?? string.Empty, out var fallback))
        {
            fallback = types.TryGetValue(row.Type, out var byType) ? byType : types[LedgerAccountTypes.Liability];
        }

        return (fallback.Line, fallback.Alternative, true);
    }

    private sealed class ClassificationContext(string standard)
    {
        private readonly string _family = StatutoryStandards.For(standard).Jurisdiction;
        private readonly string _scheme = StatutoryStandards.Scheme(standard);
        private Dictionary<string, LineDefinition>? _all;
        private LineCatalog? _balanceSheet;
        private LineCatalog? _incomeStatement;

        public void Place(StatutoryAccountBalance row, ClassificationResult result)
        {
            _all ??= AllDefinitions(_family);
            var balanceDefinitions = StatutoryReferenceData.Definitions(_family, "balance_sheet");
            var incomeDefinitions = StatutoryReferenceData.Definitions(_family, "income_statement", "total_cost");
            var isIncome = LedgerBalanceTypes.IsIncome(row.Type);
            var definitions = isIncome ? incomeDefinitions : balanceDefinitions;
            var catalog = isIncome
                ? _incomeStatement ??= new LineCatalog(incomeDefinitions.Values, _scheme)
                : _balanceSheet ??= new LineCatalog(balanceDefinitions.Values, _scheme);

            var balance = row.Debit - row.Credit;
            var (line, alternative, isFallback) = Rule(_family, row, _all);
            var target = line;
            var amount = Natural(definitions.GetValueOrDefault(line), balance);
            if (alternative is not null)
            {
                if (amount < 0m)
                {
                    target = alternative;
                    amount = Natural(balanceDefinitions.GetValueOrDefault(alternative), balance);
                }

                result.Bifront.Add(new BifrontAccountDto
                {
                    AccountCode = row.Code,
                    AccountName = row.Name,
                    Balance = SfMoney.Text(balance),
                    Line = target,
                    Side = string.Equals(target, line, StringComparison.Ordinal) ? "normal" : "opposite",
                });
            }

            var leaf = catalog.ResolveLeaf(target, definitions) ?? catalog.ResolveLeaf(target, _all);
            if (leaf is null)
            {
                return;
            }

            if (isFallback)
            {
                result.Unmapped.Add(new UnmappedAccountDto { AccountCode = row.Code, AccountName = row.Name, Line = leaf });
            }

            (isIncome ? result.IncomeLeaves : result.BalanceLeaves).Accumulate(leaf, amount);
            result.AddSource(leaf, new AccountSourceDto(row.Code, row.Name, SfMoney.Text(amount), target));
        }

        private static decimal Natural(LineDefinition? line, decimal balance) =>
            line is null || DebitSides.Contains(line.Side, StringComparer.Ordinal) ? balance : -balance;
    }
}
