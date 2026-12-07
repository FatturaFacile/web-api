// <copyright file="GeneralLedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// Reads the lines of the general ledger listing (Laravel "GeneralLedgerExportService::entries"): the lines of the posted and
/// reversed journals of the statutory book between two days, optionally of one account and of one kind of source document.
/// </summary>
/// <param name="lines">The journal line repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class GeneralLedgerReader(
    IRepository<JournalLine> lines,
    IRepository<JournalEntry> entries,
    IRepository<LedgerAccount> accounts,
    IQueryExecutor executor)
{
    /// <summary>
    /// Reads the lines, oldest first.
    /// </summary>
    /// <param name="first">The first posting day.</param>
    /// <param name="last">The last posting day.</param>
    /// <param name="accountCode">The code of the account the listing is restricted to, if any.</param>
    /// <param name="source">The source filter: "all", "invoices", "payments" or "banking".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines by posting date, journal number and line number.</returns>
    public Task<IReadOnlyList<GeneralLedgerEntry>> EntriesAsync(DateOnly first, DateOnly last, string? accountCode, string? source, CancellationToken cancellationToken) =>
        EntriesCoreAsync(first, last, accountCode, GeneralLedgerSources.TypesOf(source), cancellationToken);

    private async Task<IReadOnlyList<GeneralLedgerEntry>> EntriesCoreAsync(DateOnly first, DateOnly last, string? accountCode, IReadOnlyList<string>? types, CancellationToken cancellationToken)
    {
        var journals = entries.Query()
            .Where(e => (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed) && e.LedgerType == JournalTypes.StatutoryLedger)
            .Where(e => e.PostingDate >= first && e.PostingDate <= last);
        if (types is not null)
        {
            var wanted = types.ToList();
            journals = journals.Where(e => e.SourceDocumentType != null && wanted.Contains(e.SourceDocumentType));
        }

        var query =
            from line in lines.Query()
            join entry in journals on line.JournalEntryId equals entry.Id
            join account in accounts.Query() on line.AccountId equals account.Id
            where accountCode == null || account.AccountCode == accountCode
            select new Row(entry.Id, entry.PostingDate, entry.EntryNumber, entry.SourceDocumentType, line.LineNumber, account.AccountCode, account.Name, line.Description, entry.Description, line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount);
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return
        [
            .. found
                .OrderBy(r => r.PostingDate)
                .ThenBy(r => r.EntryNumber, StringComparer.Ordinal)
                .ThenBy(r => r.LineNumber)
                .Select(r => new GeneralLedgerEntry(
                    r.EntryId,
                    r.PostingDate,
                    r.EntryNumber,
                    r.Source,
                    r.AccountCode,
                    r.AccountName,
                    string.IsNullOrWhiteSpace(r.LineDescription) ? r.EntryDescription : r.LineDescription,
                    r.FunctionalDebit ?? r.Debit,
                    r.FunctionalCredit ?? r.Credit)),
        ];
    }

    private sealed record Row(Guid EntryId, DateOnly PostingDate, string EntryNumber, string? Source, int LineNumber, string AccountCode, string AccountName, string LineDescription, string EntryDescription, decimal? FunctionalDebit, decimal Debit, decimal? FunctionalCredit, decimal Credit);
}
