// <copyright file="FinancialRatiosService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Reads the result of a fiscal year and its closing balance sheet from the statutory book and computes the financial ratios (see
/// <see cref="RatioCalculator"/>). Balance sheet accounts are grouped by their reporting class; equity accounts without a class
/// count as equity.
/// </summary>
/// <param name="reader">The postings reader.</param>
/// <param name="classes">The reporting classes of the accounts.</param>
/// <param name="currency">The accounting currency.</param>
public sealed class FinancialRatiosService(LedgerReportReader reader, AccountReportingClasses classes, AccountingCurrency currency)
{
    private static readonly string[] AssetTypes = [LedgerAccountTypes.Asset, LedgerAccountTypes.Wip];

    /// <summary>
    /// Builds the ratios of a fiscal year.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ratios.</returns>
    public Task<FinancialRatiosDto> BuildAsync(FiscalYear year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(year);
        return BuildCoreAsync(year, cancellationToken);
    }

    private static decimal ClassBalance(IReadOnlyList<AccountMovement> movements, IReadOnlyDictionary<Guid, string> byAccount, string reportingClass) =>
        movements
            .Where(m => !IsIncome(m.AccountType) && byAccount.TryGetValue(m.AccountId, out var found) && string.Equals(found, reportingClass, StringComparison.Ordinal))
            .Sum(m => m.Net);

    private static bool IsIncome(string accountType) => LedgerBalanceReader.IncomeTypes.Contains(accountType, StringComparer.Ordinal);

    private static decimal Net(IReadOnlyList<AccountMovement> movements, string accountType) =>
        movements.Where(m => string.Equals(m.AccountType, accountType, StringComparison.Ordinal)).Sum(m => m.Net);

    private static decimal EquityBalance(IReadOnlyList<AccountMovement> movements, IReadOnlyDictionary<Guid, string> byAccount) =>
        -movements
            .Where(m => !IsIncome(m.AccountType) && IsEquity(m, byAccount))
            .Sum(m => m.Net);

    private static bool IsEquity(AccountMovement movement, IReadOnlyDictionary<Guid, string> byAccount) =>
        byAccount.TryGetValue(movement.AccountId, out var found)
            ? string.Equals(found, ReportingClasses.Equity, StringComparison.Ordinal)
            : string.Equals(movement.AccountType, LedgerAccountTypes.Equity, StringComparison.Ordinal);

    private async Task<FinancialRatiosDto> BuildCoreAsync(FiscalYear year, CancellationToken cancellationToken)
    {
        var filter = ReportFilter.From(ledger: null, costCenterId: null, profitCenterId: null, projectId: null);
        var byAccount = await classes.LoadAsync(cancellationToken).ConfigureAwait(false);
        var balances = await reader.MovementsAsync(first: null, year.EndDate, filter, excludeClosing: false, cancellationToken).ConfigureAwait(false);
        var period = await reader.MovementsAsync(year.StartDate, year.EndDate, filter, excludeClosing: true, cancellationToken).ConfigureAwait(false);
        var revenue = -Net(period, LedgerAccountTypes.Revenue);
        var cogs = Net(period, LedgerAccountTypes.Cogs);
        var netIncome = revenue - cogs - Net(period, LedgerAccountTypes.Expense);
        var openResult = -balances.Where(m => IsIncome(m.AccountType)).Sum(m => m.Net);
        var inputs = new RatioInputs(
            revenue,
            cogs,
            netIncome,
            ClassBalance(balances, byAccount, ReportingClasses.Cash),
            ClassBalance(balances, byAccount, ReportingClasses.Receivable),
            ClassBalance(balances, byAccount, ReportingClasses.Inventory),
            ClassBalance(balances, byAccount, ReportingClasses.OtherCurrentAsset),
            -ClassBalance(balances, byAccount, ReportingClasses.CurrentLiability),
            -ClassBalance(balances, byAccount, ReportingClasses.NonCurrentLiability),
            EquityBalance(balances, byAccount) + openResult,
            balances.Where(m => AssetTypes.Contains(m.AccountType, StringComparer.Ordinal)).Sum(m => m.Net),
            year.EndDate.DayNumber - year.StartDate.DayNumber + 1);
        var code = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        return RatioCalculator.Build(year.Id, year.StartDate, year.EndDate, code, inputs);
    }
}
