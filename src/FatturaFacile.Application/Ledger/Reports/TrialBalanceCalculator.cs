// <copyright file="TrialBalanceCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Builds the rows of a trial balance from the balance before the range and the postings inside it.
/// </summary>
public static class TrialBalanceCalculator
{
    /// <summary>
    /// Builds the trial balance of one range: the closing balance of an account is its opening balance plus the postings of the range;
    /// an account without postings and with a zero balance is left out.
    /// </summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="opening">The postings before the range.</param>
    /// <param name="period">The postings inside the range.</param>
    /// <param name="twoColumns">Whether only the balances are shown.</param>
    /// <param name="scale">The currency the amounts are shown in.</param>
    /// <returns>The rows and totals.</returns>
    public static TrialBalanceSectionDto Build(DateOnly from, DateOnly to, IReadOnlyList<AccountMovement> opening, IReadOnlyList<AccountMovement> period, bool twoColumns, PresentationScale scale)
    {
        ArgumentNullException.ThrowIfNull(opening);
        ArgumentNullException.ThrowIfNull(period);
        ArgumentNullException.ThrowIfNull(scale);
        var rows = new List<TrialBalanceRowDto>();
        var debit = 0m;
        var credit = 0m;
        var balanceDebit = 0m;
        var balanceCredit = 0m;
        foreach (var account in opening.Concat(period).GroupBy(m => m.AccountId).Select(g => g.First()).OrderBy(m => m.AccountCode, StringComparer.Ordinal))
        {
            var before = opening.Where(m => m.AccountId == account.AccountId).Sum(m => m.Net);
            var movement = period.Where(m => m.AccountId == account.AccountId).ToList();
            var periodDebit = movement.Sum(m => m.Debit);
            var periodCredit = movement.Sum(m => m.Credit);
            var balance = before + periodDebit - periodCredit;
            if (movement.Count == 0 && balance == 0m)
            {
                continue;
            }

            var accountDebit = Math.Max(balance, 0m);
            var accountCredit = Math.Max(-balance, 0m);
            debit += periodDebit;
            credit += periodCredit;
            balanceDebit += accountDebit;
            balanceCredit += accountCredit;
            rows.Add(new TrialBalanceRowDto(
                account.AccountId,
                account.AccountCode,
                account.AccountName,
                account.AccountType,
                twoColumns ? null : scale.Text(periodDebit),
                twoColumns ? null : scale.Text(periodCredit),
                scale.Text(accountDebit),
                scale.Text(accountCredit)));
        }

        var totals = new TrialBalanceTotalsDto(
            twoColumns ? null : scale.Text(debit),
            twoColumns ? null : scale.Text(credit),
            scale.Text(balanceDebit),
            scale.Text(balanceCredit));
        return new TrialBalanceSectionDto(LedgerDateFormat.Day(from), LedgerDateFormat.Day(to), rows, totals);
    }
}
