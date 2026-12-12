// <copyright file="BankBalanceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// Reads the balance of the bank accounts three ways (Laravel "BankBalanceService"): in the books (the posted lines of the ledger
/// account of the bank, in the currency of the account), on the latest statement, and in the snapshot the bank reported.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="statements">The bank statements.</param>
/// <param name="snapshots">The balance snapshots.</param>
/// <param name="lines">The journal lines.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="executor">The query executor.</param>
public sealed class BankBalanceReader(
    IRepository<BankAccount> bankAccounts,
    IRepository<BankStatement> statements,
    IRepository<BankAccountBalance> snapshots,
    IRepository<JournalLine> lines,
    IRepository<JournalEntry> entries,
    IQueryExecutor executor)
{
    /// <summary>
    /// Reads the balances of the active bank accounts on a day, by currency and bank name.
    /// </summary>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One balance per account.</returns>
    public async Task<IReadOnlyList<BankAccountBalanceDto>> BalancesAtAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var active = await bankAccounts.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false);
        List<BankAccountBalanceDto> balances = [];
        foreach (var account in active.OrderBy(a => a.Currency, StringComparer.Ordinal).ThenBy(a => a.BankName, StringComparer.Ordinal))
        {
            balances.Add(await BalanceOfAsync(account, date, cancellationToken).ConfigureAwait(false));
        }

        return balances;
    }

    /// <summary>
    /// Reads the balance of one bank account on a day.
    /// </summary>
    /// <param name="account">The bank account.</param>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance.</returns>
    public Task<BankAccountBalanceDto> BalanceOfAsync(BankAccount account, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        return BalanceOfCoreAsync(account, date, cancellationToken);
    }

    /// <summary>
    /// Reads the day by day balance of one bank account.
    /// </summary>
    /// <param name="account">The bank account.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The history; without a ledger account the opening balance is empty and so are the days.</returns>
    public Task<BankBalanceHistoryDto> HistoryAsync(BankAccount account, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        return HistoryCoreAsync(account, from, to, cancellationToken);
    }

    private static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    private async Task<BankAccountBalanceDto> BalanceOfCoreAsync(BankAccount account, DateOnly date, CancellationToken cancellationToken)
    {
        var iban = account.Iban;
        var statement = (await executor.ToListAsync(
            statements.Query()
                .Where(s => s.AccountIban == iban && s.StatementDate <= date && s.ClosingBalance != null)
                .OrderByDescending(s => s.StatementDate)
                .Take(1),
            cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var accountId = account.Id;
        var snapshot = (await snapshots.ListAsync(b => b.BankAccountId == accountId && b.BalanceDate == date, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var book = account.GlAccountId is { } ledgerAccount
            ? await OpeningBalanceAsync(ledgerAccount, account.Currency, date.AddDays(1), cancellationToken).ConfigureAwait(false)
            : (decimal?)null;
        return new BankAccountBalanceDto(
            account.Id,
            account.BankName,
            account.Iban,
            account.Currency,
            date,
            book,
            statement?.ClosingBalance is { } closing ? Round(closing) : null,
            statement?.StatementDate,
            snapshot is null ? null : Round(snapshot.LedgerBalance),
            Round(account.CurrentBalance));
    }

    private async Task<BankBalanceHistoryDto> HistoryCoreAsync(BankAccount account, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var atEnd = await BalanceOfCoreAsync(account, to, cancellationToken).ConfigureAwait(false);
        if (account.GlAccountId is not { } ledgerAccount)
        {
            return new BankBalanceHistoryDto(account.Id, account.Currency, from, to, OpeningBalance: null, Days: [], atEnd);
        }

        var opening = await OpeningBalanceAsync(ledgerAccount, account.Currency, from, cancellationToken).ConfigureAwait(false);
        var postings = await executor.ToListAsync(
            Posted(ledgerAccount, account.Currency, l => l.PostingDate >= from && l.PostingDate <= to),
            cancellationToken).ConfigureAwait(false);
        var running = opening;
        List<BankBalanceDayDto> days = [];
        foreach (var day in postings.GroupBy(p => p.PostingDate).OrderBy(g => g.Key))
        {
            var debit = day.Sum(p => p.Debit);
            var credit = day.Sum(p => p.Credit);
            running += debit - credit;
            days.Add(new BankBalanceDayDto(day.Key, Round(debit), Round(credit), Round(running)));
        }

        return new BankBalanceHistoryDto(account.Id, account.Currency, from, to, opening, days, atEnd);
    }

    private IQueryable<Posting> Posted(Guid ledgerAccountId, string currency, Expression<Func<JournalLine, bool>> within)
    {
        var posted = entries.Query()
            .Where(e => e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed)
            .Where(e => e.LedgerType == JournalTypes.StatutoryLedger);
        return from line in lines.Query().Where(l => l.AccountId == ledgerAccountId).Where(l => l.Currency == currency).Where(within)
               join entry in posted on line.JournalEntryId equals entry.Id
               select new Posting(line.PostingDate, line.DebitAmount, line.CreditAmount);
    }

    private async Task<decimal> OpeningBalanceAsync(Guid ledgerAccountId, string currency, DateOnly before, CancellationToken cancellationToken)
    {
        var postings = await executor.ToListAsync(Posted(ledgerAccountId, currency, l => l.PostingDate < before), cancellationToken).ConfigureAwait(false);
        return Round(postings.Sum(p => p.Debit - p.Credit));
    }

    private sealed record Posting(DateOnly PostingDate, decimal Debit, decimal Credit);
}
