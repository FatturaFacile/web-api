// <copyright file="BankLineCategoryPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Books the ledger entry of a bank statement line that pays no invoice (a bank fee, interest, a tax payment...): a credit debits
/// the bank and credits the ledger account of the category, a debit does the opposite. A line without a ledger account code or
/// without a known bank ledger account books nothing. The entry goes through <see cref="LedgerSourcePoster"/> with the source
/// "bank_statement", so a line is booked once; a missing fiscal period or a lock refuses the line with a 422 error.
/// </summary>
/// <param name="accounts">The ledger account repository.</param>
/// <param name="poster">The ledger source poster.</param>
public sealed class BankLineCategoryPoster(IRepository<LedgerAccount> accounts, LedgerSourcePoster poster)
{
    /// <summary>
    /// Books the entry of a categorised line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="bankLedgerAccountId">The ledger account of the bank, if known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the line books nothing.</returns>
    /// <exception cref="RequestValidationException">The ledger account code does not exist, or the period is closed.</exception>
    public Task<Guid?> PostAsync(BankStatementLine line, Guid? bankLedgerAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        return PostCoreAsync(line, bankLedgerAccountId, cancellationToken);
    }

    /// <summary>
    /// Reverses the entry a line booked, if it booked one.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="date">The date of the reversal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entry is reversed.</returns>
    public Task UndoAsync(BankStatementLine line, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        return UndoCoreAsync(line, date, cancellationToken);
    }

    private async Task<Guid?> PostCoreAsync(BankStatementLine line, Guid? bankLedgerAccountId, CancellationToken cancellationToken)
    {
        if (bankLedgerAccountId is not { } bank || string.IsNullOrEmpty(line.LedgerAccountCode))
        {
            return null;
        }

        var code = line.LedgerAccountCode;
        var counter = (await accounts.ListAsync(a => a.AccountCode == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw RequestValidationException.ForField("ledger_account_code", "The selected ledger account code is invalid.");
        var credit = string.Equals(line.Direction, BankingVocabulary.Credit, StringComparison.Ordinal);
        var label = $"Bank statement line: {line.ReconciliationCategory}";
        JournalPostingLine[] lines =
        [
            new() { AccountId = bank, DebitAmount = credit ? line.Amount : 0m, CreditAmount = credit ? 0m : line.Amount, Currency = line.Currency, Description = label },
            new() { AccountId = counter.Id, DebitAmount = credit ? 0m : line.Amount, CreditAmount = credit ? line.Amount : 0m, Currency = line.Currency, Description = label },
        ];
        var posted = await poster.PostAsync(new SourcePosting(JournalTypes.BankStatementSource, line.Id, line.BookingDate, label, lines, line.EntryReference), cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task UndoCoreAsync(BankStatementLine line, DateOnly date, CancellationToken cancellationToken)
    {
        var entry = await poster.FindAsync(JournalTypes.BankStatementSource, line.Id, cancellationToken).ConfigureAwait(false);
        if (entry is not null)
        {
            _ = await poster.ReverseAsync(entry.Id, date, "Bank statement line unmatched", cancellationToken).ConfigureAwait(false);
        }
    }
}
