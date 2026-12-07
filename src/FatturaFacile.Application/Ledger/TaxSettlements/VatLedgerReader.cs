// <copyright file="VatLedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Reads the posted lines of the statutory book on the VAT accounts of a period. The entries of the settlements themselves (the
/// settlement and its payment), the opening and the closing entries are left out: they move the VAT accounts without being operations.
/// </summary>
/// <param name="lines">The journal line repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class VatLedgerReader(
    IRepository<JournalLine> lines,
    IRepository<JournalEntry> entries,
    IRepository<LedgerAccount> accounts,
    IQueryExecutor executor)
{
    /// <summary>
    /// Reads the lines posted on some accounts between two days, oldest first.
    /// </summary>
    /// <param name="accountIds">The VAT accounts.</param>
    /// <param name="first">The first day.</param>
    /// <param name="last">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines by posting date, journal number and line number.</returns>
    public Task<IReadOnlyList<VatLedgerRow>> RowsAsync(IReadOnlyCollection<Guid> accountIds, DateOnly first, DateOnly last, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accountIds);
        return accountIds.Count == 0 ? Task.FromResult<IReadOnlyList<VatLedgerRow>>([]) : RowsCoreAsync(accountIds, first, last, cancellationToken);
    }

    private async Task<IReadOnlyList<VatLedgerRow>> RowsCoreAsync(IReadOnlyCollection<Guid> accountIds, DateOnly first, DateOnly last, CancellationToken cancellationToken)
    {
        var ids = accountIds.ToList();
        var query =
            from line in lines.Query()
            where ids.Contains(line.AccountId)
            join entry in Operations(first, last) on line.JournalEntryId equals entry.Id
            join account in accounts.Query() on line.AccountId equals account.Id
            select new Row(entry.Id, entry.PostingDate, entry.EntryNumber, line.LineNumber, account.Id, account.AccountCode, line.Description, entry.Description, line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount, line.VatCodeId, line.VatBaseAmount, line.VatRatePercent, line.VatTreatment);
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return
        [
            .. found
                .OrderBy(r => r.PostingDate)
                .ThenBy(r => r.EntryNumber, StringComparer.Ordinal)
                .ThenBy(r => r.LineNumber)
                .Select(r => new VatLedgerRow(
                    r.EntryId,
                    r.PostingDate,
                    r.EntryNumber,
                    r.LineNumber,
                    r.AccountId,
                    r.AccountCode,
                    string.IsNullOrWhiteSpace(r.LineDescription) ? r.EntryDescription : r.LineDescription,
                    r.FunctionalDebit ?? r.Debit,
                    r.FunctionalCredit ?? r.Credit,
                    r.VatCodeId,
                    r.VatBase,
                    r.VatRate,
                    r.VatTreatment)),
        ];
    }

    private IQueryable<JournalEntry> Operations(DateOnly first, DateOnly last) =>
        entries.Query()
            .Where(e => (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed) && e.LedgerType == JournalTypes.StatutoryLedger)
            .Where(e => e.JournalType != JournalTypes.Opening && e.JournalType != JournalTypes.Closing)
            .Where(e => e.SourceDocumentType != JournalTypes.OpeningBalanceSource && e.SourceDocumentType != JournalTypes.YearEndClosingSource)
            .Where(e => e.SourceDocumentType != JournalTypes.VatSettlementSource && e.SourceDocumentType != JournalTypes.VatSettlementPaymentSource)
            .Where(e => e.PostingDate >= first && e.PostingDate <= last);

    private sealed record Row(Guid EntryId, DateOnly PostingDate, string EntryNumber, int LineNumber, Guid AccountId, string AccountCode, string LineDescription, string EntryDescription, decimal? FunctionalDebit, decimal Debit, decimal? FunctionalCredit, decimal Credit, Guid? VatCodeId, decimal VatBase, decimal? VatRate, string? VatTreatment);
}
