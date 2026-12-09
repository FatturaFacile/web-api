// <copyright file="DesktopJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DTOs;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Accounting;

/// <summary>
/// The prima nota of the desktop on top of the module journal: it creates, posts and reverses the manual entries and reads the
/// entries and the movements the trial balance and the account ledger work on. The entries live in the module journal (journal
/// entries and lines of the module ledger), not in the legacy general ledger rows.
/// </summary>
/// <param name="entries">The journal entry repository.</param>
/// <param name="lines">The journal line repository.</param>
/// <param name="accounts">The ledger account repository.</param>
/// <param name="posting">The journal posting service.</param>
/// <param name="calendar">The desktop fiscal calendar.</param>
/// <param name="periods">The fiscal period resolver.</param>
/// <param name="actor">The actor of the postings.</param>
public sealed class DesktopJournal(
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines,
    IRepository<LedgerAccount> accounts,
    JournalPostingService posting,
    DesktopFiscalCalendar calendar,
    FiscalPeriodResolver periods,
    ClosingActor actor)
{
    /// <summary>
    /// Creates a manual entry, posted at once or left as a draft (not saved: the caller saves).
    /// </summary>
    /// <param name="request">The entry to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry as the prima nota shows it.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The period is closed or locked, or the entry is refused.</exception>
    public Task<GeneralLedgerEntryDto> CreateAsync(DesktopJournalRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CreateCoreAsync(request, cancellationToken);
    }

    /// <summary>
    /// Posts a draft entry (not saved: the caller saves).
    /// </summary>
    /// <param name="entryId">The entry identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The posted entry.</returns>
    /// <exception cref="KeyNotFoundException">The entry does not exist.</exception>
    public async Task<GeneralLedgerEntryDto> PostAsync(Guid entryId, CancellationToken cancellationToken = default)
    {
        if (await entries.GetByIdAsync(entryId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw new KeyNotFoundException("Journal entry not found.");
        }

        var posted = await posting.PostDraftAsync(entryId, actor.Id, cancellationToken).ConfigureAwait(false);
        return await ToDtoAsync(posted.Entry, posted.Lines, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Reverses a posted entry with an opposite entry on the reversal date (not saved: the caller saves).
    /// </summary>
    /// <param name="entryId">The entry to reverse.</param>
    /// <param name="date">The date of the reversal.</param>
    /// <param name="reason">The reason, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversal entry.</returns>
    /// <exception cref="KeyNotFoundException">The entry does not exist.</exception>
    public async Task<GeneralLedgerEntryDto> ReverseAsync(Guid entryId, DateTime date, string? reason, CancellationToken cancellationToken = default)
    {
        if (await entries.GetByIdAsync(entryId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw new KeyNotFoundException("Journal entry not found.");
        }

        var day = DateOnly.FromDateTime(date);
        await calendar.EnsureOpenAsync(day, cancellationToken).ConfigureAwait(false);
        var reversal = await posting.ReverseAsync(entryId, day, reason, actor.Id, cancellationToken).ConfigureAwait(false);
        return await ToDtoAsync(reversal.Entry, reversal.Lines, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the entries of the active tenant, the latest first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries with their lines.</returns>
    public async Task<IReadOnlyList<GeneralLedgerEntryDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var all = await entries.ListAsync(e => e.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        var ordered = all.OrderByDescending(static e => e.PostingDate).ThenByDescending(static e => e.EntryNumber, StringComparer.Ordinal).ToList();
        var allLines = (await lines.ListAsync(l => l.DeletedAt == null, cancellationToken).ConfigureAwait(false)).ToLookup(static l => l.JournalEntryId);
        var byAccount = (await accounts.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(static a => a.Id);

        return [.. ordered.Select(e => ToDto(e, [.. allLines[e.Id].OrderBy(static l => l.LineNumber)], byAccount))];
    }

    /// <summary>
    /// Returns the posted movements of a ledger book up to a date, the facts the trial balance sums.
    /// </summary>
    /// <param name="book">The ledger book.</param>
    /// <param name="to">The last day.</param>
    /// <param name="costCenterId">The cost center to restrict the lines to, if any.</param>
    /// <returns>The facts.</returns>
    public IReadOnlyList<LedgerFact> Facts(LedgerBook book, DateTime to, Guid? costCenterId)
    {
        var rows = (
            from line in lines.Query()
            join entry in PostedEntries(book, to) on line.JournalEntryId equals entry.Id
            where costCenterId == null || line.CostCenterId == costCenterId
            select new { line.AccountId, entry.PostingDate, line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount }).ToList();

        return [.. rows.Select(static r => new LedgerFact(r.AccountId, ToDateTime(r.PostingDate), r.FunctionalDebit ?? r.DebitAmount, r.FunctionalCredit ?? r.CreditAmount))];
    }

    /// <summary>
    /// Returns the posted movements of one account of a ledger book up to a date, the movements the account ledger lists.
    /// </summary>
    /// <param name="accountId">The account.</param>
    /// <param name="book">The ledger book.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The movements.</returns>
    public IReadOnlyList<AccountMovement> Movements(Guid accountId, LedgerBook book, DateTime to)
    {
        var rows = (
            from line in lines.Query()
            join entry in PostedEntries(book, to) on line.JournalEntryId equals entry.Id
            where line.AccountId == accountId
            select new { entry.Id, entry.EntryNumber, entry.PostingDate, LineDescription = line.Description, EntryDescription = entry.Description, line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount }).ToList();

        return
        [
            .. rows.Select(static r => new AccountMovement(
                r.Id,
                r.EntryNumber,
                ToDateTime(r.PostingDate),
                string.IsNullOrWhiteSpace(r.LineDescription) ? r.EntryDescription : r.LineDescription,
                r.FunctionalDebit ?? r.DebitAmount,
                r.FunctionalCredit ?? r.CreditAmount)),
        ];
    }

    private static DateTime ToDateTime(DateOnly date) => date.ToDateTime(TimeOnly.MinValue);

    private static GeneralLedgerEntryDto ToDto(JournalEntry entry, IReadOnlyList<JournalLine> entryLines, IReadOnlyDictionary<Guid, LedgerAccount> byAccount)
    {
        var isReversal = string.Equals(entry.JournalType, JournalTypes.Reversing, StringComparison.Ordinal);
        var isReversed = string.Equals(entry.Status, JournalStatuses.Reversed, StringComparison.Ordinal);
        var dto = new GeneralLedgerEntryDto
        {
            Id = entry.Id,
            TenantId = entry.TenantId ?? Guid.Empty,
            EntryNumber = entry.EntryNumber,
            PostingDate = ToDateTime(entry.PostingDate),
            DocumentDate = ToDateTime(entry.DocumentDate),
            Description = entry.Description,
            SourceDocumentType = entry.SourceDocumentType,
            ReferenceId = entry.SourceDocumentId,
            IsLocked = entry.IsPosted || isReversed,
            LedgerType = DesktopLedgerBooks.FromLedgerType(entry.LedgerType),
            PostedAt = entry.PostedAt,
            ReversalOfEntryId = isReversal ? entry.ReversalJournalEntryId : null,
            ReversalReason = null,
            IsReversed = isReversed,
            TotalDebit = entryLines.Sum(static l => l.LedgerDebit()),
            TotalCredit = entryLines.Sum(static l => l.LedgerCredit()),
        };

        foreach (var line in entryLines)
        {
            _ = byAccount.TryGetValue(line.AccountId, out var account);
            dto.Lines.Add(new GeneralLedgerLineDto
            {
                Id = line.Id,
                GeneralLedgerEntryId = entry.Id,
                AccountId = line.AccountId,
                AccountCode = account?.AccountCode ?? string.Empty,
                AccountName = account?.Name ?? string.Empty,
                LineNumber = line.LineNumber,
                CostCenterId = line.CostCenterId,
                Debit = line.LedgerDebit(),
                Credit = line.LedgerCredit(),
                Description = line.Description,
            });
        }

        return dto;
    }

    private IQueryable<JournalEntry> PostedEntries(LedgerBook book, DateTime to)
    {
        var ledgerType = DesktopLedgerBooks.ToLedgerType(book);
        var last = DateOnly.FromDateTime(to);
        return entries.Query().Where(e => (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed) && e.LedgerType == ledgerType && e.PostingDate <= last);
    }

    private async Task<GeneralLedgerEntryDto> CreateCoreAsync(DesktopJournalRequest request, CancellationToken cancellationToken)
    {
        var day = DateOnly.FromDateTime(request.PostingDate);
        await calendar.EnsureOpenAsync(day, cancellationToken).ConfigureAwait(false);

        var period = await periods.ForDateAsync(day, cancellationToken).ConfigureAwait(false);
        var posted = await posting.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = period.Id,
                PostingDate = day,
                DocumentDate = DateOnly.FromDateTime(request.DocumentDate ?? request.PostingDate),
                Description = request.Description,
                SourceDocumentType = request.SourceDocumentType,
                SourceDocumentId = request.ReferenceId,
                EntryNumber = string.IsNullOrWhiteSpace(request.EntryNumber) ? null : request.EntryNumber,
                LedgerType = DesktopLedgerBooks.ToLedgerType(request.Book),
                Status = request.PostImmediately ? JournalStatuses.Posted : JournalStatuses.Draft,
                Lines =
                [
                    .. request.Lines
                        .Where(static l => l.Debit != 0m || l.Credit != 0m)
                        .Select(l => new JournalPostingLine
                        {
                            AccountId = l.AccountId,
                            DebitAmount = l.Debit,
                            CreditAmount = l.Credit,
                            Description = string.IsNullOrWhiteSpace(l.Description) ? request.Description : l.Description,
                            CostCenterId = l.CostCenterId,
                        }),
                ],
            },
            actor.Id,
            cancellationToken).ConfigureAwait(false);

        return await ToDtoAsync(posted.Entry, posted.Lines, cancellationToken).ConfigureAwait(false);
    }

    private async Task<GeneralLedgerEntryDto> ToDtoAsync(JournalEntry entry, IReadOnlyList<JournalLine> entryLines, CancellationToken cancellationToken)
    {
        var ids = entryLines.Select(static l => l.AccountId).Distinct().ToList();
        var byAccount = (await accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(static a => a.Id);
        return ToDto(entry, entryLines, byAccount);
    }
}
