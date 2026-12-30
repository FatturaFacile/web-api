// <copyright file="IntercompanyCashFlowBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Builds the consolidated cash flow statement by the indirect method from the accounts of a run and of its opening run. The class
/// of an account is the reporting class of the chart of the entity that holds it; an account without a class counts as other
/// operating. A difference to the change of cash that the classification cannot explain is shown as unreconciled.
/// </summary>
public static class IntercompanyCashFlowBuilder
{
    private const string Operating = "operating";

    private const string Investing = "investing";

    private const string Financing = "financing";

    private const string Fx = "fx";

    private const string Unclassified = "change_unclassified";

    private static readonly (string Class, string Code)[] WorkingCapital =
    [
        (ReportingClasses.Receivable, "change_receivables"),
        (ReportingClasses.Inventory, "change_inventories"),
        (ReportingClasses.OtherCurrentAsset, "change_other_current_assets"),
        (ReportingClasses.CurrentLiability, "change_current_liabilities"),
    ];

    /// <summary>Builds the statement.</summary>
    /// <param name="run">The run.</param>
    /// <param name="closing">The accounts of the run.</param>
    /// <param name="openingRunId">The opening run, if any.</param>
    /// <param name="opening">The accounts of the opening run.</param>
    /// <param name="classes">The reporting class by account code.</param>
    /// <param name="translationReserveCode">The account of the translation reserve.</param>
    /// <returns>The statement.</returns>
    public static IntercompanyCashFlowDto Build(
        ConsolidationRun run,
        IReadOnlyList<IntercompanyAccountFigure> closing,
        Guid? openingRunId,
        IReadOnlyList<IntercompanyAccountFigure> opening,
        IReadOnlyDictionary<string, string> classes,
        string translationReserveCode)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(closing);
        ArgumentNullException.ThrowIfNull(opening);
        ArgumentNullException.ThrowIfNull(classes);
        var now = closing.ToDictionary(a => a.Code, StringComparer.Ordinal);
        var before = opening.ToDictionary(a => a.Code, StringComparer.Ordinal);
        var working = WorkingCapital.ToDictionary(w => w.Code, _ => 0m, StringComparer.Ordinal);
        working[Unclassified] = 0m;
        var unclassified = new List<string>();
        var closingCash = 0m;
        var openingCash = 0m;
        var nonCash = 0m;
        var investing = 0m;
        var equityNow = 0m;
        var equityBefore = 0m;
        var debt = 0m;
        var reserve = 0m;
        foreach (var code in now.Keys.Union(before.Keys, StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            var type = (now.GetValueOrDefault(code) ?? before[code]).Type;
            var current = now.GetValueOrDefault(code)?.Net ?? 0m;
            var previous = before.GetValueOrDefault(code)?.Net ?? 0m;
            var delta = current - previous;
            var found = classes.GetValueOrDefault(code);
            if (string.Equals(code, translationReserveCode, StringComparison.Ordinal))
            {
                reserve += delta;
            }
            else if (IsIncome(type))
            {
                nonCash += string.Equals(found, ReportingClasses.NonCashExpense, StringComparison.Ordinal) ? current : 0m;
            }
            else if (string.Equals(type, LedgerAccountTypes.Equity, StringComparison.Ordinal))
            {
                equityNow -= current;
                equityBefore -= previous;
            }
            else if (string.Equals(found, ReportingClasses.Cash, StringComparison.Ordinal))
            {
                closingCash += current;
                openingCash += previous;
            }
            else if (string.Equals(found, ReportingClasses.NonCurrentAsset, StringComparison.Ordinal))
            {
                investing -= delta;
            }
            else if (string.Equals(found, ReportingClasses.NonCurrentLiability, StringComparison.Ordinal))
            {
                debt -= delta;
            }
            else
            {
                var line = WorkingCapital.FirstOrDefault(w => string.Equals(w.Class, found, StringComparison.Ordinal)).Code ?? Unclassified;
                if (string.Equals(line, Unclassified, StringComparison.Ordinal))
                {
                    unclassified.Add(code);
                }

                working[line] -= delta;
            }
        }

        var result = Result(closing);
        investing -= nonCash;
        var financingEquity = equityNow - (equityBefore + Result(opening));
        var operating = result + nonCash + working.Values.Sum();
        var financing = financingEquity + debt;
        var fx = -reserve;
        var netChange = operating + investing + financing + fx;
        return new IntercompanyCashFlowDto
        {
            RunId = run.Id,
            Currency = run.GroupCurrency,
            Method = "indirect",
            OpeningRunId = openingRunId,
            OpeningAvailable = openingRunId is not null,
            Operating = IntercompanyNumbers.Amount(operating),
            Investing = IntercompanyNumbers.Amount(investing),
            Financing = IntercompanyNumbers.Amount(financing),
            FxEffect = IntercompanyNumbers.Amount(fx),
            NetChange = IntercompanyNumbers.Amount(netChange),
            OpeningCash = IntercompanyNumbers.Amount(openingCash),
            ClosingCash = IntercompanyNumbers.Amount(closingCash),
            Unreconciled = IntercompanyNumbers.Amount(closingCash - openingCash - netChange),
            Lines =
            [
                Line("result_of_the_period", Operating, result),
                Line("non_cash_expenses", Operating, nonCash),
                .. WorkingCapital.Select(w => Line(w.Code, Operating, working[w.Code])),
                Line(Unclassified, Operating, working[Unclassified]),
                Line("net_investment", Investing, investing),
                Line("equity_movements", Financing, financingEquity),
                Line("non_current_liabilities", Financing, debt),
                Line("translation_effect", Fx, fx),
            ],
            UnclassifiedAccounts = unclassified,
        };
    }

    private static bool IsIncome(string type) => LedgerBalanceReader.IncomeTypes.Contains(type, StringComparer.Ordinal);

    private static decimal Result(IEnumerable<IntercompanyAccountFigure> accounts) => -accounts.Where(a => IsIncome(a.Type)).Sum(a => a.Net);

    private static IntercompanyCashFlowLineDto Line(string code, string section, decimal amount) => new()
    {
        Code = code,
        Section = section,
        LabelKey = "intercompany.statements.cashflow.line." + code,
        Amount = IntercompanyNumbers.Amount(amount),
    };
}
