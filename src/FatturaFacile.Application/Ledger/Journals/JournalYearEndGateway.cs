// <copyright file="JournalYearEndGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The journal side of the year-end closing (Laravel "PeriodClosingService" and "PeriodClosingLedgerBooks" ledger work): the result of a
/// year in a book, the closing entry that brings the revenue and expense accounts to zero against retained earnings, the opening entry
/// of the next year with the balance sheet balances, and their reversal when the year is reopened. The statutory book numbers its
/// entries "YE-CLOSE-{year}" and "OPEN-{year}" (with "-R{n}" for a repeated closing), the other books "YE-CLOSE-{year}-{BOOK}" and
/// "OPEN-{year}-{BOOK}" and their own source types. Every method is idempotent: a closing or opening already posted is returned.
/// </summary>
/// <param name="posting">The posting service.</param>
/// <param name="balances">The balance reader.</param>
/// <param name="postingAccounts">The default posting accounts.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="lines">The journal line repository.</param>
/// <param name="locks">The period lock repository.</param>
public sealed class JournalYearEndGateway(
    JournalPostingService posting,
    LedgerBalanceReader balances,
    LedgerPostingAccounts postingAccounts,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines,
    IRepository<PeriodLock> locks) : IYearEndJournalGateway
{
    /// <inheritdoc/>
    public Task<decimal> NetResultAsync(FiscalYear year, LedgerBook book, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(year);
        return NetResultCoreAsync(year, book.ToApiName(), cancellationToken);
    }

    /// <inheritdoc/>
    public Task<YearEndJournal?> FindClosingAsync(FiscalYear year, LedgerBook book, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(year);
        return FindClosingCoreAsync(year, book, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<YearEndClosingResult> CloseAsync(YearEndClosingRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CloseCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<YearEndJournal?> OpenAsync(YearEndOpeningRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return OpenCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task ReverseAsync(YearEndReversalRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ReverseCoreAsync(request, cancellationToken);
    }

    private static string ClosingSource(LedgerBook book) =>
        book == LedgerBook.Statutory ? JournalTypes.YearEndClosingSource : JournalTypes.YearEndClosingSource + "_" + book.ToApiName();

    private static string OpeningSource(LedgerBook book) =>
        book == LedgerBook.Statutory ? JournalTypes.OpeningBalanceSource : JournalTypes.OpeningBalanceSource + "_" + book.ToApiName();

    private static string BookSuffix(LedgerBook book, string? statutoryRevision) =>
        book == LedgerBook.Statutory ? statutoryRevision ?? string.Empty : "-" + book.ToApiName().ToUpperInvariant();

    private static string BookLabel(LedgerBook book) =>
        book == LedgerBook.Statutory ? string.Empty : " (" + book.ToApiName() + " ledger)";

    private static string Revision(int count) =>
        count > 0 ? "-R" + count.ToString(CultureInfo.InvariantCulture) : string.Empty;

    private static JournalPostingLine Line(Guid accountId, decimal debit, decimal credit, string description) =>
        new() { AccountId = accountId, DebitAmount = debit, CreditAmount = credit, Description = description };

    private async Task<decimal> NetResultCoreAsync(FiscalYear year, string ledgerType, CancellationToken cancellationToken)
    {
        var rows = await balances.IncomeMovementsAsync(year.StartDate, year.EndDate, ledgerType, cancellationToken).ConfigureAwait(false);
        return JournalAmounts.Ledger(rows.Sum(r => r.Credit - r.Debit));
    }

    private async Task<YearEndJournal?> FindClosingCoreAsync(FiscalYear year, LedgerBook book, CancellationToken cancellationToken)
    {
        var source = ClosingSource(book);
        var yearId = year.Id;
        var ledger = book.ToApiName();
        var found = (await entries.ListAsync(
                e => e.SourceDocumentType == source && e.SourceDocumentId == yearId && e.LedgerType == ledger,
                cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(e => string.Equals(e.JournalType, JournalTypes.Closing, StringComparison.Ordinal) && string.Equals(e.Status, JournalStatuses.Posted, StringComparison.Ordinal));
        return found is null ? null : await ToJournalAsync(found, cancellationToken).ConfigureAwait(false);
    }

    private async Task<YearEndJournal> ToJournalAsync(JournalEntry entry, CancellationToken cancellationToken)
    {
        var entryId = entry.Id;
        var count = await lines.CountAsync(l => l.JournalEntryId == entryId, cancellationToken).ConfigureAwait(false);
        return new YearEndJournal(entry.Id, entry.EntryNumber, count, entry.PostingDate);
    }

    private async Task<YearEndClosingResult> CloseCoreAsync(YearEndClosingRequest request, CancellationToken cancellationToken)
    {
        var year = request.Year;
        var book = request.Book;
        var ledger = book.ToApiName();
        var rows = await balances.IncomeMovementsAsync(year.StartDate, year.EndDate, ledger, cancellationToken).ConfigureAwait(false);
        var net = JournalAmounts.Ledger(rows.Sum(r => r.Credit - r.Debit));
        var existing = await FindClosingCoreAsync(year, book, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return new YearEndClosingResult(existing, net);
        }

        var closingLines = new List<JournalPostingLine>();
        foreach (var row in rows)
        {
            var creditMinusDebit = JournalAmounts.Ledger(row.Credit - row.Debit);
            if (creditMinusDebit != 0m)
            {
                var isCredit = creditMinusDebit > 0m;
                closingLines.Add(Line(
                    row.AccountId,
                    isCredit ? creditMinusDebit : 0m,
                    isCredit ? 0m : -creditMinusDebit,
                    $"Year-end closing of {row.AccountCode} to the result of the year"));
            }
        }

        if (closingLines.Count == 0)
        {
            return new YearEndClosingResult(Journal: null, NetIncome: 0m);
        }

        if (net != 0m)
        {
            var retained = await postingAccounts.RequireAsync(PostingAccountRoles.RetainedEarnings, cancellationToken).ConfigureAwait(false);
            var isProfit = net > 0m;
            closingLines.Add(Line(
                retained.Id,
                isProfit ? 0m : -net,
                isProfit ? net : 0m,
                isProfit ? "Net income of the year to retained earnings" : "Net loss of the year from retained earnings"));
        }

        var entryNumber = "YE-CLOSE-" + year.YearCode + BookSuffix(book, Revision(request.Revision));
        var posted = await posting.PostYearEndClosingAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = request.ClosingPeriod.Id,
                PostingDate = year.EndDate,
                DocumentDate = year.EndDate,
                EntryNumber = entryNumber,
                LedgerType = ledger,
                Description = $"Year-end financial closing for {year.YearCode}{BookLabel(book)}",
                SourceDocumentType = ClosingSource(book),
                SourceDocumentId = year.Id,
                Lines = closingLines,
            },
            request.Actor,
            cancellationToken).ConfigureAwait(false);
        return new YearEndClosingResult(new YearEndJournal(posted.Entry.Id, posted.Entry.EntryNumber, posted.Lines.Count, posted.Entry.PostingDate), net);
    }

    private async Task<YearEndJournal?> OpenCoreAsync(YearEndOpeningRequest request, CancellationToken cancellationToken)
    {
        var year = request.Year;
        var book = request.Book;
        var source = OpeningSource(book);
        var yearId = year.Id;
        var ledger = book.ToApiName();
        var existing = (await entries.ListAsync(
                e => e.SourceDocumentType == source && e.SourceDocumentId == yearId && e.LedgerType == ledger,
                cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(e => !string.Equals(e.JournalType, JournalTypes.Reversing, StringComparison.Ordinal) && string.Equals(e.Status, JournalStatuses.Posted, StringComparison.Ordinal));
        if (existing is not null)
        {
            return await ToJournalAsync(existing, cancellationToken).ConfigureAwait(false);
        }

        var openingLines = await OpeningLinesAsync(year, ledger, cancellationToken).ConfigureAwait(false);
        if (request.NextYear is not { } next || openingLines.Count == 0)
        {
            return null;
        }

        var first = request.FirstPeriod ?? throw FiscalCalendarErrors.PeriodMissing();
        var priorOpenings = await entries.CountAsync(e => e.SourceDocumentType == source && e.SourceDocumentId == yearId, cancellationToken).ConfigureAwait(false);
        var posted = await posting.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = first.Id,
                PostingDate = next.StartDate,
                DocumentDate = next.StartDate,
                EntryNumber = "OPEN-" + next.YearCode + BookSuffix(book, Revision(priorOpenings)),
                LedgerType = ledger,
                JournalType = JournalTypes.Opening,
                Description = $"Opening balances carried forward from {year.YearCode}{BookLabel(book)}",
                SourceDocumentType = source,
                SourceDocumentId = year.Id,
                BankBalanceManaged = true,
                Lines = openingLines,
            },
            request.Actor,
            cancellationToken).ConfigureAwait(false);
        return new YearEndJournal(posted.Entry.Id, posted.Entry.EntryNumber, posted.Lines.Count, posted.Entry.PostingDate);
    }

    private async Task<List<JournalPostingLine>> OpeningLinesAsync(FiscalYear year, string ledger, CancellationToken cancellationToken)
    {
        var rows = await balances.ClosedBalancesAsync(year.EndDate, ledger, cancellationToken).ConfigureAwait(false);
        var result = new List<JournalPostingLine>();
        foreach (var row in rows)
        {
            var net = JournalAmounts.Ledger(row.Debit - row.Credit);
            if (net != 0m)
            {
                var isDebit = net > 0m;
                result.Add(Line(row.AccountId, isDebit ? net : 0m, isDebit ? 0m : -net, $"Opening balance from {year.YearCode}"));
            }
        }

        return result;
    }

    private async Task ReverseCoreAsync(YearEndReversalRequest request, CancellationToken cancellationToken)
    {
        var year = request.Year;
        if (request.ClosingJournalId is { } closingId
            && await entries.GetByIdAsync(closingId, cancellationToken).ConfigureAwait(false) is { IsPosted: true })
        {
            _ = await posting.ReverseAsync(closingId, year.EndDate, $"Fiscal year {year.YearCode} reopened: {request.Reason}", request.Actor, cancellationToken).ConfigureAwait(false);
        }

        var yearId = year.Id;
        var openings = await entries.ListAsync(
            e => e.SourceDocumentType == JournalTypes.OpeningBalanceSource
                && e.SourceDocumentId == yearId
                && e.Status == JournalStatuses.Posted
                && e.JournalType != JournalTypes.Reversing,
            cancellationToken).ConfigureAwait(false);
        foreach (var opening in openings)
        {
            var periodId = opening.FiscalPeriodId;
            foreach (var periodLock in await locks.ListAsync(l => l.FiscalPeriodId == periodId, cancellationToken).ConfigureAwait(false))
            {
                periodLock.Unlock();
                locks.Update(periodLock);
            }

            _ = await posting.ReverseAsync(opening.Id, opening.PostingDate, $"Prior fiscal year {year.YearCode} reopened: {request.Reason}", request.Actor, cancellationToken).ConfigureAwait(false);
        }
    }
}
