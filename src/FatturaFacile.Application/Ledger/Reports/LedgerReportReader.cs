// <copyright file="LedgerReportReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Reads the postings the ledger reports are made of. Posted and reversed journals of one book count (a reversal cancels its original),
/// the opening journals never do (they repeat balances that are in the ledger already). Every amount is in the accounting currency of
/// the tenant. The sums are made in memory: the decimal columns cannot be summed by every database provider.
/// </summary>
/// <param name="lines">The journal line repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class LedgerReportReader(
    IRepository<JournalLine> lines,
    IRepository<JournalEntry> entries,
    IRepository<LedgerAccount> accounts,
    IQueryExecutor executor)
{
    /// <summary>
    /// Sums the postings of the accounts between two dates.
    /// </summary>
    /// <param name="first">The first posting date, or <see langword="null"/> for the beginning.</param>
    /// <param name="last">The last posting date, or <see langword="null"/> for no end.</param>
    /// <param name="filter">The book and dimensions.</param>
    /// <param name="excludeClosing">Whether the closing journals are left out (the figures before the year-end entries).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts with their debit and credit, by account code.</returns>
    public Task<IReadOnlyList<AccountMovement>> MovementsAsync(DateOnly? first, DateOnly? last, ReportFilter filter, bool excludeClosing, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return MovementsCoreAsync(first, last, filter, excludeClosing, cancellationToken);
    }

    /// <summary>
    /// Reads the lines posted on an account between two dates, in order of posting date, entry number and line number.
    /// </summary>
    /// <param name="accountId">The account.</param>
    /// <param name="first">The first posting date.</param>
    /// <param name="last">The last posting date.</param>
    /// <param name="filter">The book and dimensions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<ReportLine>> LinesAsync(Guid accountId, DateOnly first, DateOnly last, ReportFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return LinesCoreAsync(accountId, first, last, filter, cancellationToken);
    }

    /// <summary>
    /// Sums the postings of the income statement accounts by value of an analysis dimension, in the statutory book and without closing
    /// journals. Postings without a value of the dimension are left out.
    /// </summary>
    /// <param name="dimension">The dimension, see <see cref="ReportDimensions"/>.</param>
    /// <param name="first">The first posting date.</param>
    /// <param name="last">The last posting date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The postings by dimension value and account type.</returns>
    public Task<IReadOnlyList<DimensionMovement>> DimensionMovementsAsync(string dimension, DateOnly first, DateOnly last, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dimension);
        return DimensionMovementsCoreAsync(dimension, first, last, cancellationToken);
    }

    private static Guid Pick(string dimension, DimensionPosting posting) => dimension switch
    {
        ReportDimensions.CostCenter => posting.CostCenterId!.Value,
        ReportDimensions.ProfitCenter => posting.ProfitCenterId!.Value,
        _ => posting.ProjectId!.Value,
    };

    private IQueryable<JournalLine> Dimensioned(ReportFilter filter)
    {
        var query = lines.Query();
        if (filter.CostCenterId is { } costCenterId)
        {
            query = query.Where(l => l.CostCenterId == costCenterId);
        }

        if (filter.ProfitCenterId is { } profitCenterId)
        {
            query = query.Where(l => l.ProfitCenterId == profitCenterId);
        }

        if (filter.ProjectId is { } projectId)
        {
            query = query.Where(l => l.ProjectId == projectId);
        }

        return query;
    }

    private IQueryable<JournalEntry> PostedEntries(string ledgerType, DateOnly? first, DateOnly? last, bool excludeClosing)
    {
        var query = entries.Query()
            .Where(e => (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed) && e.LedgerType == ledgerType)
            .Where(e => e.JournalType != JournalTypes.Opening && e.SourceDocumentType != JournalTypes.OpeningBalanceSource);
        if (excludeClosing)
        {
            query = query.Where(e => e.JournalType != JournalTypes.Closing && e.SourceDocumentType != JournalTypes.YearEndClosingSource);
        }

        if (first is { } start)
        {
            query = query.Where(e => e.PostingDate >= start);
        }

        if (last is { } end)
        {
            query = query.Where(e => e.PostingDate <= end);
        }

        return query;
    }

    private async Task<IReadOnlyList<AccountMovement>> MovementsCoreAsync(DateOnly? first, DateOnly? last, ReportFilter filter, bool excludeClosing, CancellationToken cancellationToken)
    {
        var query =
            from line in Dimensioned(filter)
            join entry in PostedEntries(filter.LedgerType, first, last, excludeClosing) on line.JournalEntryId equals entry.Id
            join account in accounts.Query() on line.AccountId equals account.Id
            select new Posting(account.Id, account.AccountCode, account.Name, account.AccountType, line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount);
        var postings = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return
        [
            .. postings
                .GroupBy(p => (p.AccountId, p.Code, p.Name, p.Type))
                .Select(g => new AccountMovement(g.Key.AccountId, g.Key.Code, g.Key.Name, g.Key.Type, g.Sum(p => p.FunctionalDebit ?? p.Debit), g.Sum(p => p.FunctionalCredit ?? p.Credit)))
                .OrderBy(m => m.AccountCode, StringComparer.Ordinal),
        ];
    }

    private async Task<IReadOnlyList<ReportLine>> LinesCoreAsync(Guid accountId, DateOnly first, DateOnly last, ReportFilter filter, CancellationToken cancellationToken)
    {
        var query =
            from line in Dimensioned(filter)
            where line.AccountId == accountId
            join entry in PostedEntries(filter.LedgerType, first, last, excludeClosing: false) on line.JournalEntryId equals entry.Id
            select new Row(entry.Id, entry.PostingDate, entry.EntryNumber, entry.JournalNumber, line.LineNumber, line.Description, entry.Description, line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .OrderBy(r => r.PostingDate)
                .ThenBy(r => r.EntryNumber, StringComparer.Ordinal)
                .ThenBy(r => r.LineNumber)
                .Select(r => new ReportLine(
                    r.EntryId,
                    r.PostingDate,
                    r.EntryNumber,
                    r.JournalNumber,
                    r.LineNumber,
                    string.IsNullOrWhiteSpace(r.LineDescription) ? r.EntryDescription : r.LineDescription,
                    r.FunctionalDebit ?? r.Debit,
                    r.FunctionalCredit ?? r.Credit)),
        ];
    }

    private async Task<IReadOnlyList<DimensionMovement>> DimensionMovementsCoreAsync(string dimension, DateOnly first, DateOnly last, CancellationToken cancellationToken)
    {
        var types = LedgerBalanceReader.IncomeTypes.ToList();
        var source = dimension switch
        {
            ReportDimensions.CostCenter => lines.Query().Where(l => l.CostCenterId != null),
            ReportDimensions.ProfitCenter => lines.Query().Where(l => l.ProfitCenterId != null),
            _ => lines.Query().Where(l => l.ProjectId != null),
        };
        var query =
            from line in source
            join entry in PostedEntries(JournalTypes.StatutoryLedger, first, last, excludeClosing: true) on line.JournalEntryId equals entry.Id
            join account in accounts.Query() on line.AccountId equals account.Id
            where types.Contains(account.AccountType)
            select new DimensionPosting(line.CostCenterId, line.ProfitCenterId, line.ProjectId, account.AccountType, line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount);
        var postings = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return
        [
            .. postings
                .GroupBy(p => (Id: Pick(dimension, p), p.AccountType))
                .Select(g => new DimensionMovement(g.Key.Id, g.Key.AccountType, g.Sum(p => p.FunctionalDebit ?? p.Debit), g.Sum(p => p.FunctionalCredit ?? p.Credit))),
        ];
    }

    private sealed record Posting(Guid AccountId, string Code, string Name, string Type, decimal? FunctionalDebit, decimal Debit, decimal? FunctionalCredit, decimal Credit);

    private sealed record Row(Guid EntryId, DateOnly PostingDate, string EntryNumber, int? JournalNumber, int LineNumber, string LineDescription, string EntryDescription, decimal? FunctionalDebit, decimal Debit, decimal? FunctionalCredit, decimal Credit);

    private sealed record DimensionPosting(Guid? CostCenterId, Guid? ProfitCenterId, Guid? ProjectId, string AccountType, decimal? FunctionalDebit, decimal Debit, decimal? FunctionalCredit, decimal Credit);
}
