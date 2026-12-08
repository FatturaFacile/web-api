// <copyright file="ItalianVatErarioAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat;

/// <summary>
/// The Erario c/IVA account of the company: the one of the VAT settings, else the account with code 2210.
/// </summary>
/// <param name="settings">The VatTaxSetting repository.</param>
/// <param name="accounts">The LedgerAccount repository.</param>
/// <param name="lines">The JournalLine repository.</param>
/// <param name="journals">The JournalEntry repository.</param>
/// <param name="executor">The executor.</param>
public sealed class ItalianVatErarioAccount(
    IRepository<VatTaxSetting> settings,
    IRepository<LedgerAccount> accounts,
    IRepository<JournalLine> lines,
    IRepository<JournalEntry> journals,
    IQueryExecutor executor)
{
    /// <summary>The code of the standard Erario c/IVA account.</summary>
    public const string DefaultCode = "2210";

    /// <summary>Finds the account.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier, or <see langword="null"/> when there is none.</returns>
    public async Task<Guid?> FindAsync(CancellationToken cancellationToken)
    {
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (setting?.SettlementAccountId is { } configured)
        {
            return configured;
        }

        var found = await accounts.ListAsync(a => a.AccountCode == DefaultCode, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : found[0].Id;
    }

    /// <summary>
    /// Gets what the account holds from the posted and reversed entries of a year: credit (to pay) minus debit (payments and
    /// credit positions).
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance; zero without an account.</returns>
    public async Task<decimal> BalanceAsync(int year, CancellationToken cancellationToken)
    {
        if (await FindAsync(cancellationToken).ConfigureAwait(false) is not { } account)
        {
            return 0m;
        }

        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var query =
            from line in lines.Query()
            where line.AccountId == account
            join entry in journals.Query()
                .Where(e => (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed) && e.PostingDate >= first && e.PostingDate <= last)
                on line.JournalEntryId equals entry.Id
            select new { line.CreditAmount, line.DebitAmount };
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return found.Sum(r => r.CreditAmount - r.DebitAmount);
    }
}
