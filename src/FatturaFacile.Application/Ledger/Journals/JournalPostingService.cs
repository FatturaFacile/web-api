// <copyright file="JournalPostingService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The one way into the journal (Laravel "DoubleEntryPostingService"). Every line keeps its amounts in the transaction currency and gets
/// its debit and credit in the accounting currency of the tenant, which is what every balance and report sums: a line in the accounting
/// currency has rate 1; a line in another currency is converted at the rate the caller states or, without one, at the rate of the
/// exchange-rate service on the posting date; without either the posting is refused. An entry must balance in the accounting currency;
/// a conversion residual of at most 0.01 goes to a rounding line on the rounding account of the default posting accounts.
/// Everything that can fail is checked before the first row is added, so a refused journal leaves nothing behind in the unit of work.
/// The audit ledger, the domain events and the treasury bank postings of Laravel are not ported. Callers run it inside a transaction.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="lines">The journal line repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="guard">The posting date guard.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="postingAccounts">The default posting accounts.</param>
/// <param name="numbers">The libro giornale numbering.</param>
/// <param name="subledgers">The subledger writer.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one way into the journal.")]
public sealed class JournalPostingService(
    IRepository<FiscalPeriod> periods,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines,
    IRepository<LedgerAccount> accounts,
    IPostingDateGuard guard,
    AccountingCurrency currency,
    LedgerPostingAccounts postingAccounts,
    JournalNumberAssigner numbers,
    JournalSubledgerWriter subledgers,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Tells whether the lines can make an entry: no negative amount, something to post, and balanced. Lines all in one currency (or
    /// without currency) must balance exactly in it; lines in several currencies must balance once converted at their stated rates, up
    /// to the rounding the posting absorbs.
    /// </summary>
    /// <param name="balanceLines">The lines.</param>
    /// <returns><see langword="true"/> when the lines can be posted.</returns>
    public static bool ValidateBalance(IReadOnlyList<BalanceLine> balanceLines)
    {
        ArgumentNullException.ThrowIfNull(balanceLines);
        if (balanceLines.Count == 0)
        {
            return false;
        }

        var debit = 0m;
        var credit = 0m;
        var functionalDebit = 0m;
        var functionalCredit = 0m;
        var currencies = new HashSet<string>(StringComparer.Ordinal);
        foreach (var line in balanceLines)
        {
            var lineDebit = JournalAmounts.Ledger(line.Debit);
            var lineCredit = JournalAmounts.Ledger(line.Credit);
            if (lineDebit < 0m || lineCredit < 0m)
            {
                return false;
            }

            var rate = line.ExchangeRate is > 0m ? JournalAmounts.Rate(line.ExchangeRate.Value) : 1m;
            _ = currencies.Add((line.Currency ?? string.Empty).Trim().ToUpperInvariant());
            debit += lineDebit;
            credit += lineCredit;
            functionalDebit += JournalAmounts.Ledger(lineDebit * rate);
            functionalCredit += JournalAmounts.Ledger(lineCredit * rate);
        }

        return currencies.Count <= 1
            ? debit == credit && debit > 0m
            : Math.Abs(functionalDebit - functionalCredit) <= JournalAmounts.MaxConversionRounding && functionalDebit > 0m;
    }

    /// <summary>
    /// Builds a number for a journal that has none: "JE-" followed by the day and six random characters.
    /// </summary>
    /// <param name="now">The current instant.</param>
    /// <returns>The entry number.</returns>
    public static string NewEntryNumber(DateTime now) =>
        string.Create(CultureInfo.InvariantCulture, $"JE-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}");

    /// <summary>
    /// Writes a journal and, when it is asked as posted, posts it.
    /// </summary>
    /// <param name="request">The journal.</param>
    /// <param name="actor">The user, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal with its lines.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The journal is refused: unbalanced, period closed or locked, unknown account.</exception>
    public async Task<PostedJournal> CreateAndPostAsync(JournalPostingRequest request, Guid? actor, CancellationToken cancellationToken)
    {
        var written = await CreateAndPostManyAsync([request], actor, cancellationToken).ConfigureAwait(false);
        return written[0];
    }

    /// <summary>
    /// Writes several journals (the parallel books of one entry) all or none: each is checked before any is added.
    /// </summary>
    /// <param name="requests">The journals.</param>
    /// <param name="actor">The user, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journals with their lines, in the order of the requests.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A journal is refused.</exception>
    public Task<IReadOnlyList<PostedJournal>> CreateAndPostManyAsync(IReadOnlyList<JournalPostingRequest> requests, Guid? actor, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requests);
        return CreateAndPostManyCoreAsync(requests, actor, cancellationToken);
    }

    /// <summary>
    /// Writes the closing entry of a fiscal year: the only entry that may be posted to a period that is locked by the closing.
    /// </summary>
    /// <param name="request">The journal.</param>
    /// <param name="actor">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal with its lines.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The journal is refused.</exception>
    public Task<PostedJournal> PostYearEndClosingAsync(JournalPostingRequest request, Guid actor, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return PostYearEndClosingCoreAsync(request, actor, cancellationToken);
    }

    /// <summary>
    /// Posts a draft, or a journal waiting for approval. A journal that is posted already is returned as it is.
    /// </summary>
    /// <param name="journalId">The journal.</param>
    /// <param name="actor">The user, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The posted journal with its lines.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The journal does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The journal is in a status that cannot be posted.</exception>
    /// <exception cref="Exceptions.RequestValidationException">The lines do not balance.</exception>
    /// <exception cref="Exceptions.PeriodLockedException">The period is locked.</exception>
    public async Task<PostedJournal> PostDraftAsync(Guid journalId, Guid? actor, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(journalId, cancellationToken).ConfigureAwait(false) ?? throw JournalErrors.JournalMissing();
        var entryLines = await LinesOfAsync(entry.Id, cancellationToken).ConfigureAwait(false);
        if (entry.IsPosted)
        {
            return new PostedJournal(entry, entryLines);
        }

        if (!entry.IsDraft && !entry.IsPendingApproval)
        {
            throw JournalErrors.CannotPost(entry.Status);
        }

        var period = await periods.GetByIdAsync(entry.FiscalPeriodId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.PeriodMissing();
        AssertDateInPeriod(entry.PostingDate, period);
        if (!await guard.AcceptsAsync(period, PeriodLockChecker.GeneralLedger, cancellationToken).ConfigureAwait(false))
        {
            throw JournalErrors.DraftPeriodLocked(period.PeriodName);
        }

        var debit = entryLines.Sum(l => l.LedgerDebit());
        if (debit != entryLines.Sum(l => l.LedgerCredit()) || debit <= 0m)
        {
            throw JournalErrors.UnbalancedDraft();
        }

        if (!await guard.TryReserveAsync(period, PeriodLockChecker.GeneralLedger, cancellationToken).ConfigureAwait(false))
        {
            throw JournalErrors.DraftPeriodLocked(period.PeriodName);
        }

        entry.Post(clock.UtcNow, actor);
        await numbers.AssignAsync(entry, period, cancellationToken).ConfigureAwait(false);
        entries.Update(entry);
        var ids = entryLines.Select(l => l.AccountId).Distinct().ToList();
        var lineAccounts = (await accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var opened = new SubledgerOpenItems();
        foreach (var line in entryLines)
        {
            if (lineAccounts.TryGetValue(line.AccountId, out var account))
            {
                await subledgers.PostLineAsync(entry, line, account, new JournalPostingLine { AccountId = line.AccountId }, opened, cancellationToken).ConfigureAwait(false);
            }
        }

        return new PostedJournal(entry, entryLines);
    }

    /// <summary>
    /// Reverses a posted journal: writes the storno entry (the same lines with debit and credit swapped) in the fiscal period of the
    /// date and marks the original as reversed.
    /// </summary>
    /// <param name="journalId">The journal to reverse.</param>
    /// <param name="date">The date of the reversal.</param>
    /// <param name="reason">The reason, if any.</param>
    /// <param name="actor">The user, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversal with its lines.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The journal does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The journal is not posted or is the entry of a VAT settlement.</exception>
    /// <exception cref="Exceptions.RequestValidationException">No period contains the date.</exception>
    /// <exception cref="Exceptions.PeriodLockedException">The period is locked.</exception>
    public async Task<PostedJournal> ReverseAsync(Guid journalId, DateOnly date, string? reason, Guid? actor, CancellationToken cancellationToken)
    {
        var original = await entries.GetByIdAsync(journalId, cancellationToken).ConfigureAwait(false) ?? throw JournalErrors.JournalMissing();
        if (!original.IsPosted)
        {
            throw JournalErrors.OnlyPostedReversible();
        }

        if (string.Equals(original.SourceDocumentType, JournalTypes.VatSettlementSource, StringComparison.Ordinal)
            || string.Equals(original.SourceDocumentType, JournalTypes.VatSettlementPaymentSource, StringComparison.Ordinal))
        {
            throw JournalErrors.VatSettlementNotReversible();
        }

        var candidates = PostingDateGuard.ForLedger(
            await periods.ListAsync(p => p.StartDate <= date && p.EndDate >= date, cancellationToken).ConfigureAwait(false),
            original.LedgerType);
        var target = candidates.Count > 0 ? candidates[0] : throw JournalErrors.NoPeriodForDate(date);
        if (!await guard.TryReserveAsync(target, PeriodLockChecker.GeneralLedger, cancellationToken).ConfigureAwait(false))
        {
            throw JournalErrors.TargetPeriodLocked(target.PeriodName);
        }

        var originalLines = await LinesOfAsync(original.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var description = "Reversal of " + original.EntryNumber + (string.IsNullOrEmpty(reason) ? string.Empty : ": " + reason);
        var reversal = new JournalEntry(
            target.Id,
            Truncate("REV-" + original.EntryNumber, JournalTypes.EntryNumberMaxLength),
            date,
            date,
            Truncate(description, JournalTypes.DescriptionMaxLength),
            original.LedgerType,
            JournalTypes.Reversing);
        reversal.LinkSource(original.SourceDocumentType, original.SourceDocumentId, original.DocumentNumber, original.BatchId, recurringJournalId: null, workflowInstanceId: null);
        reversal.ReverseOf(original.Id);
        reversal.AssignBranch(original.BranchId);
        reversal.SetTotal(original.TotalAmount);
        reversal.Post(now, actor);
        await entries.AddAsync(reversal, cancellationToken).ConfigureAwait(false);

        var reference = Truncate("REV-" + original.EntryNumber, JournalLine.ReferenceMaxLength);
        var reversalLines = new List<JournalLine>();
        foreach (var line in originalLines)
        {
            var swapped = new JournalLine(
                reversal.Id,
                date,
                reversalLines.Count + 1,
                line.AccountId,
                Truncate("Reversal: " + line.Description, JournalTypes.LineDescriptionMaxLength),
                line.CreditAmount,
                line.DebitAmount,
                line.Currency,
                line.ExchangeRate,
                line.FunctionalCredit,
                line.FunctionalDebit);
            swapped.Dimension(line.CostCenterId, line.ProfitCenterId, line.ProjectId);
            swapped.Partner(line.PartnerType, line.PartnerId);
            swapped.Vat(line.VatCodeId, line.VatBaseAmount, line.VatTaxAmount, line.VatRatePercent, line.VatTreatment);
            swapped.Clear(isCleared: true, reference);
            await lines.AddAsync(swapped, cancellationToken).ConfigureAwait(false);
            reversalLines.Add(swapped);
            await subledgers.ReverseLineAsync(original, reversal, line, swapped, cancellationToken).ConfigureAwait(false);
        }

        original.MarkReversed(date, reversal.Id, now, actor);
        entries.Update(original);
        await numbers.AssignAsync(reversal, target, cancellationToken).ConfigureAwait(false);
        return new PostedJournal(reversal, reversalLines);
    }

    /// <summary>
    /// Reads the lines of a journal by line number.
    /// </summary>
    /// <param name="journalId">The journal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<JournalLine>> LinesOfAsync(Guid journalId, CancellationToken cancellationToken) =>
        [.. (await lines.ListAsync(l => l.JournalEntryId == journalId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber)];

    private static void AssertDateInPeriod(DateOnly date, FiscalPeriod period)
    {
        if (date < period.StartDate || date > period.EndDate)
        {
            throw JournalErrors.DateOutsidePeriod(date, period.PeriodName);
        }
    }

    private static string Truncate(string text, int maxLength) => text.Length <= maxLength ? text : text[..maxLength];

    private static DateOnly DateWithin(FiscalPeriod period, DateOnly today)
    {
        var latest = today > period.EndDate ? period.EndDate : today;
        return latest < period.StartDate ? period.StartDate : latest;
    }

    private async Task<IReadOnlyList<PostedJournal>> CreateAndPostManyCoreAsync(IReadOnlyList<JournalPostingRequest> requests, Guid? actor, CancellationToken cancellationToken)
    {
        var prepared = new List<PreparedJournal>();
        foreach (var request in requests)
        {
            if (string.Equals(request.JournalType, JournalTypes.Closing, StringComparison.Ordinal))
            {
                throw JournalErrors.Posting("Closing entries are generated only by the fiscal year closing.");
            }

            prepared.Add(await PrepareAsync(request, actor, isYearEndClosing: false, cancellationToken).ConfigureAwait(false));
        }

        var written = new List<PostedJournal>();
        foreach (var journal in prepared)
        {
            written.Add(await PersistAsync(journal, cancellationToken).ConfigureAwait(false));
        }

        return written;
    }

    private async Task<PostedJournal> PostYearEndClosingCoreAsync(JournalPostingRequest request, Guid actor, CancellationToken cancellationToken)
    {
        var prepared = await PrepareAsync(request with { JournalType = JournalTypes.Closing }, actor, isYearEndClosing: true, cancellationToken).ConfigureAwait(false);
        return await PersistAsync(prepared, cancellationToken).ConfigureAwait(false);
    }

    private async Task<PreparedJournal> PrepareAsync(JournalPostingRequest request, Guid? actor, bool isYearEndClosing, CancellationToken cancellationToken)
    {
        if (request.Lines.Count == 0)
        {
            throw JournalErrors.Unbalanced();
        }

        var period = await periods.GetByIdAsync(request.FiscalPeriodId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.PeriodMissing();
        var now = clock.UtcNow;
        var postingDate = request.PostingDate ?? DateWithin(period, DateOnly.FromDateTime(now));
        AssertDateInPeriod(postingDate, period);
        if (!isYearEndClosing && !await guard.AcceptsAsync(period, PeriodLockChecker.GeneralLedger, cancellationToken).ConfigureAwait(false))
        {
            throw JournalErrors.PeriodLocked(period.PeriodName);
        }

        var converted = await ConvertAsync(request.Lines, postingDate, cancellationToken).ConfigureAwait(false);
        var ids = converted.Select(c => c.Input.AccountId).Distinct().ToList();
        var known = (await accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var resolved = new List<ResolvedLine>();
        foreach (var line in converted)
        {
            var account = known.GetValueOrDefault(line.Input.AccountId) ?? throw JournalErrors.ForeignAccount(line.Input.AccountId);
            resolved.Add(new ResolvedLine(line, account));
        }

        var description = string.IsNullOrWhiteSpace(request.Description) ? "Journal Entry" : request.Description;
        var entry = new JournalEntry(
            period.Id,
            Truncate(string.IsNullOrWhiteSpace(request.EntryNumber) ? NewEntryNumber(now) : request.EntryNumber, JournalTypes.EntryNumberMaxLength),
            postingDate,
            request.DocumentDate ?? postingDate,
            Truncate(description, JournalTypes.DescriptionMaxLength),
            request.LedgerType,
            request.JournalType);
        entry.LinkSource(request.SourceDocumentType, request.SourceDocumentId, request.DocumentNumber, request.BatchId, request.RecurringJournalId, workflowInstanceId: null);
        entry.ScheduleReversal(request.AutoReverseOn);
        entry.SetTotal(JournalAmounts.Ledger(converted.Sum(c => c.FunctionalDebit)));
        if (string.Equals(request.Status, JournalStatuses.Posted, StringComparison.Ordinal))
        {
            entry.Post(now, actor);
        }
        else
        {
            entry.Hold(request.Status);
        }

        return new PreparedJournal(entry, period, resolved);
    }

    private async Task<PostedJournal> PersistAsync(PreparedJournal journal, CancellationToken cancellationToken)
    {
        var entry = journal.Entry;

        // The closing entry is the one posting into a period the closing locks, so it reserves nothing
        if (entry.IsPosted
            && !string.Equals(entry.JournalType, JournalTypes.Closing, StringComparison.Ordinal)
            && !await guard.TryReserveAsync(journal.Period, PeriodLockChecker.GeneralLedger, cancellationToken).ConfigureAwait(false))
        {
            throw JournalErrors.PeriodLocked(journal.Period.PeriodName);
        }

        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        var written = new List<JournalLine>();
        var opened = new SubledgerOpenItems();
        foreach (var resolved in journal.Lines)
        {
            var source = resolved.Line;
            var input = source.Input;
            var line = new JournalLine(
                entry.Id,
                entry.PostingDate,
                written.Count + 1,
                resolved.Account.Id,
                Truncate(string.IsNullOrWhiteSpace(input.Description) ? entry.Description : input.Description, JournalTypes.LineDescriptionMaxLength),
                source.Debit,
                source.Credit,
                source.Currency,
                source.Rate,
                source.FunctionalDebit,
                source.FunctionalCredit);
            line.Dimension(input.CostCenterId, input.ProfitCenterId, input.ProjectId);
            line.Partner(input.PartnerType, input.PartnerId);
            line.Vat(input.VatCodeId, JournalAmounts.Ledger(input.VatBaseAmount), JournalAmounts.Ledger(input.VatTaxAmount), input.VatRatePercent, input.VatTreatment);
            line.Clear(input.IsCleared || input.SettlesEntryId is not null, input.SettlesEntryId?.ToString("D", CultureInfo.InvariantCulture) ?? input.ClearingReference);
            line.Compete(input.CompetenceStartDate, input.CompetenceEndDate);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            written.Add(line);
            if (entry.IsPosted)
            {
                await subledgers.PostLineAsync(entry, line, resolved.Account, input, opened, cancellationToken).ConfigureAwait(false);
            }
        }

        if (entry.IsPosted)
        {
            await numbers.AssignAsync(entry, journal.Period, cancellationToken).ConfigureAwait(false);
        }

        return new PostedJournal(entry, written);
    }

    private async Task<List<ConvertedLine>> ConvertAsync(IReadOnlyList<JournalPostingLine> input, DateOnly date, CancellationToken cancellationToken)
    {
        var accounting = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var converted = new List<ConvertedLine>();
        var currencies = new HashSet<string>(StringComparer.Ordinal);
        var debitTotal = 0m;
        var creditTotal = 0m;
        var functionalDebitTotal = 0m;
        var functionalCreditTotal = 0m;
        foreach (var line in input)
        {
            var debit = JournalAmounts.Ledger(line.DebitAmount);
            var credit = JournalAmounts.Ledger(line.CreditAmount);
            if (debit < 0m || credit < 0m)
            {
                throw JournalErrors.Unbalanced();
            }

            var code = string.IsNullOrWhiteSpace(line.Currency) ? accounting : line.Currency.Trim().ToUpperInvariant();
            var rate = 1m;
            var functionalDebit = debit;
            var functionalCredit = credit;
            if (!string.Equals(code, accounting, StringComparison.Ordinal))
            {
                rate = line.ExchangeRate is > 0m
                    ? JournalAmounts.Rate(line.ExchangeRate.Value)
                    : await currency.RateOnAsync(code, date, cancellationToken).ConfigureAwait(false);
                functionalDebit = JournalAmounts.Ledger(debit * rate);
                functionalCredit = JournalAmounts.Ledger(credit * rate);
            }

            _ = currencies.Add(code);
            debitTotal += debit;
            creditTotal += credit;
            functionalDebitTotal += functionalDebit;
            functionalCreditTotal += functionalCredit;
            converted.Add(new ConvertedLine(line, debit, credit, code, rate, functionalDebit, functionalCredit));
        }

        if (functionalDebitTotal <= 0m || (currencies.Count == 1 && debitTotal != creditTotal))
        {
            throw JournalErrors.Unbalanced();
        }

        var residual = functionalDebitTotal - functionalCreditTotal;
        if (residual == 0m)
        {
            return converted;
        }

        if (Math.Abs(residual) > JournalAmounts.MaxConversionRounding)
        {
            throw JournalErrors.ConversionResidual(accounting, residual);
        }

        var rounding = await postingAccounts.RequireAsync(PostingAccountRoles.Rounding, cancellationToken).ConfigureAwait(false);
        var amount = JournalAmounts.Ledger(Math.Abs(residual));
        var debitSide = residual < 0m;
        var roundingLine = new JournalPostingLine
        {
            AccountId = rounding.Id,
            Description = "Rounding of the conversion into the accounting currency",
        };
        converted.Add(new ConvertedLine(roundingLine, debitSide ? amount : 0m, debitSide ? 0m : amount, accounting, 1m, debitSide ? amount : 0m, debitSide ? 0m : amount));
        return converted;
    }

    private sealed record ConvertedLine(
        JournalPostingLine Input,
        decimal Debit,
        decimal Credit,
        string Currency,
        decimal Rate,
        decimal FunctionalDebit,
        decimal FunctionalCredit);

    private sealed record ResolvedLine(ConvertedLine Line, LedgerAccount Account);

    private sealed record PreparedJournal(JournalEntry Entry, FiscalPeriod Period, IReadOnlyList<ResolvedLine> Lines);
}
