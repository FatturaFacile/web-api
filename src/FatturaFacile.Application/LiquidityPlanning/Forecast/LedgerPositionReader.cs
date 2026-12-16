// <copyright file="LedgerPositionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// Reads from the general ledger the figures the crisis indicators need (Laravel "LedgerPositionReader"): net equity (equity
/// accounts plus the result of the year to date), financial debt (non-current liabilities) and the EBITDA of the last twelve months
/// (revenue less cost of sales and operating expenses, depreciation and other non-cash expenses excluded).
/// </summary>
/// <param name="reader">The ledger report reader.</param>
/// <param name="classes">The reporting classes of the accounts.</param>
public sealed class LedgerPositionReader(LedgerReportReader reader, AccountReportingClasses classes)
{
    private static readonly string[] CreditNormalTypes = [LedgerAccountTypes.Liability, LedgerAccountTypes.Equity, LedgerAccountTypes.Revenue];

    /// <summary>Reads the position at a date.</summary>
    /// <param name="asOf">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position.</returns>
    public Task<LedgerPosition> ReadAsync(DateOnly asOf, CancellationToken cancellationToken) => ReadCoreAsync(asOf, cancellationToken);

    private static decimal Natural(AccountMovement row) =>
        CreditNormalTypes.Contains(row.AccountType, StringComparer.Ordinal) ? row.Credit - row.Debit : row.Debit - row.Credit;

    private static string? ClassOf(AccountMovement row, IReadOnlyDictionary<Guid, string> classes) =>
        classes.GetValueOrDefault(row.AccountId) ?? (string.Equals(row.AccountType, LedgerAccountTypes.Equity, StringComparison.Ordinal) ? ReportingClasses.Equity : null);

    private static decimal Result(IEnumerable<AccountMovement> rows) =>
        rows.Sum(row => row.AccountType switch
        {
            LedgerAccountTypes.Revenue => Natural(row),
            LedgerAccountTypes.Cogs or LedgerAccountTypes.Expense => -Natural(row),
            _ => 0m,
        });

    private async Task<LedgerPosition> ReadCoreAsync(DateOnly asOf, CancellationToken cancellationToken)
    {
        var filter = ReportFilter.From(ledger: null, costCenterId: null, profitCenterId: null, projectId: null);
        var byAccount = await classes.LoadAsync(cancellationToken).ConfigureAwait(false);
        var yearStart = new DateOnly(asOf.Year, 1, 1);
        var before = await reader.MovementsAsync(first: null, yearStart.AddDays(-1), filter, excludeClosing: false, cancellationToken).ConfigureAwait(false);
        var thisYear = await reader.MovementsAsync(yearStart, asOf, filter, excludeClosing: true, cancellationToken).ConfigureAwait(false);
        var equity = 0m;
        var debt = 0m;
        foreach (var row in before.Concat(thisYear.Where(r => LedgerBalanceReader.BalanceSheetTypes.Contains(r.AccountType, StringComparer.Ordinal))))
        {
            var kind = ClassOf(row, byAccount);
            if (string.Equals(kind, ReportingClasses.Equity, StringComparison.Ordinal))
            {
                equity += Natural(row);
            }
            else if (string.Equals(kind, ReportingClasses.NonCurrentLiability, StringComparison.Ordinal))
            {
                debt += Natural(row);
            }
        }

        equity += Result(thisYear);
        var trailing = await reader.MovementsAsync(asOf.AddYears(-1).AddDays(1), asOf, filter, excludeClosing: true, cancellationToken).ConfigureAwait(false);
        var ebitda = trailing.Sum(row => row.AccountType switch
        {
            LedgerAccountTypes.Revenue => Natural(row),
            LedgerAccountTypes.Cogs => -Natural(row),
            LedgerAccountTypes.Expense => string.Equals(ClassOf(row, byAccount), ReportingClasses.NonCashExpense, StringComparison.Ordinal) ? 0m : -Natural(row),
            _ => 0m,
        });
        return new LedgerPosition(LiquidityFormat.Round2(equity), LiquidityFormat.Round2(debt), LiquidityFormat.Round2(ebitda));
    }
}
