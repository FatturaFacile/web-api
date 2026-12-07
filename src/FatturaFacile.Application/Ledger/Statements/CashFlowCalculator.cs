// <copyright file="CashFlowCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Builds the cash flow statement by the indirect method from the postings of a range: net income, plus the non-cash expenses, plus the
/// cash effect of the movement of every classified balance sheet account (an asset that grows takes cash, a liability that grows gives
/// it). The cash accounts themselves are the result, not a line.
/// </summary>
public static class CashFlowCalculator
{
    /// <summary>
    /// The category of the net income line.
    /// </summary>
    public const string NetIncomeCategory = "net_income";

    /// <summary>
    /// The category of the line of the investing activities that takes back the non-cash expenses added to the operating activities: the
    /// balance sheet account they were booked against (an asset written down) is in the movement of the section, so without this line
    /// it would count twice.
    /// </summary>
    public const string NonCashCounterpartCategory = "non_cash_counterpart";

    private static readonly string[] OperatingClasses =
    [
        ReportingClasses.NonCashExpense,
        ReportingClasses.Receivable,
        ReportingClasses.Inventory,
        ReportingClasses.OtherCurrentAsset,
        ReportingClasses.CurrentLiability,
    ];

    private static readonly string[] InvestingClasses = [ReportingClasses.NonCurrentAsset];

    private static readonly string[] FinancingClasses = [ReportingClasses.NonCurrentLiability, ReportingClasses.Equity];

    private static readonly string[] BalanceSheetTypes =
    [
        LedgerAccountTypes.Asset,
        LedgerAccountTypes.Liability,
        LedgerAccountTypes.Equity,
        LedgerAccountTypes.Wip,
    ];

    /// <summary>
    /// Builds the statement.
    /// </summary>
    /// <param name="scope">The period or year the statement covers.</param>
    /// <param name="period">The postings of the range, without the closing journals.</param>
    /// <param name="classes">The reporting class of the accounts that have one.</param>
    /// <param name="openingCash">The balance of the cash accounts before the range, in the accounting currency.</param>
    /// <param name="scale">The currency the amounts are shown in.</param>
    /// <returns>The statement.</returns>
    public static CashFlowDto Build(CashFlowScope scope, IReadOnlyList<AccountMovement> period, IReadOnlyDictionary<Guid, string> classes, decimal openingCash, PresentationScale scale)
    {
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(period);
        ArgumentNullException.ThrowIfNull(classes);
        ArgumentNullException.ThrowIfNull(scale);
        var netIncome = -period.Where(m => IsIncome(m.AccountType)).Sum(m => m.Net);
        var nonCash = period
            .Where(m => IsIncome(m.AccountType) && IsClass(classes, m.AccountId, ReportingClasses.NonCashExpense))
            .Sum(m => m.Net);
        var (operating, operatingTotal) = Section(period, classes, OperatingClasses, scale, [(NetIncomeCategory, netIncome)]);
        var (investing, investingTotal) = Section(period, classes, InvestingClasses, scale, nonCash == 0m ? [] : [(NonCashCounterpartCategory, -nonCash)]);
        var (financing, financingTotal) = Section(period, classes, FinancingClasses, scale, []);
        var netChange = operatingTotal + investingTotal + financingTotal;
        var cashMovement = period
            .Where(m => !IsIncome(m.AccountType) && IsClass(classes, m.AccountId, ReportingClasses.Cash))
            .Sum(m => m.Net);
        var unclassified = -period
            .Where(m => BalanceSheetTypes.Contains(m.AccountType, StringComparer.Ordinal) && !classes.ContainsKey(m.AccountId))
            .Sum(m => m.Net);
        return new CashFlowDto(
            scope.FiscalPeriodId,
            scope.FiscalYearId,
            scale.Accounting,
            scale.Currency,
            scale.RateText,
            LedgerDateFormat.Day(scope.From),
            LedgerDateFormat.Day(scope.To),
            scale.Text(netIncome),
            operating,
            investing,
            financing,
            scale.Text(netChange),
            scale.Text(openingCash),
            scale.Text(openingCash + cashMovement),
            scale.Text(cashMovement),
            scale.Text(unclassified),
            decimal.Round(netChange - cashMovement, 2, MidpointRounding.AwayFromZero) == 0m);
    }

    private static bool IsIncome(string accountType) => LedgerBalanceReader.IncomeTypes.Contains(accountType, StringComparer.Ordinal);

    private static bool IsClass(IReadOnlyDictionary<Guid, string> classes, Guid accountId, string reportingClass) =>
        classes.TryGetValue(accountId, out var found) && string.Equals(found, reportingClass, StringComparison.Ordinal);

    private static decimal Effect(AccountMovement movement, string reportingClass) =>
        IsIncome(movement.AccountType) ? AddBack(movement, reportingClass) : -movement.Net;

    private static decimal AddBack(AccountMovement movement, string reportingClass) =>
        string.Equals(reportingClass, ReportingClasses.NonCashExpense, StringComparison.Ordinal) ? movement.Net : 0m;

    private static (CashFlowSectionDto Dto, decimal Total) Section(IReadOnlyList<AccountMovement> period, IReadOnlyDictionary<Guid, string> classes, string[] categories, PresentationScale scale, (string Category, decimal Amount)[] leading)
    {
        var lines = new List<CashFlowLineDto>();
        var total = 0m;
        foreach (var (category, amount) in leading)
        {
            lines.Add(new CashFlowLineDto(category, AccountId: null, AccountCode: null, AccountName: null, scale.Text(amount)));
            total += amount;
        }

        foreach (var movement in period)
        {
            if (!classes.TryGetValue(movement.AccountId, out var reportingClass) || !categories.Contains(reportingClass, StringComparer.Ordinal))
            {
                continue;
            }

            var effect = Effect(movement, reportingClass);
            if (effect == 0m)
            {
                continue;
            }

            lines.Add(new CashFlowLineDto(reportingClass, movement.AccountId, movement.AccountCode, movement.AccountName, scale.Text(effect)));
            total += effect;
        }

        return (new CashFlowSectionDto(lines, scale.Text(total)), total);
    }
}
