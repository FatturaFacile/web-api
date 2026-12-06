// <copyright file="AccrualClosingService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The one-click year-end closing entries of the accruals and deferrals (31 December) and their new-year reversals (1 January), with
/// strict idempotency and audit traceability (Laravel "AccrualClosingService"). Callers run it inside a transaction.
/// </summary>
/// <param name="schedule">The schedule service.</param>
/// <param name="poster">The entry poster.</param>
/// <param name="posting">The posting service.</param>
/// <param name="accruals">The accrual repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="actor">The signed-in user and the clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the closing: the schedule, the posting, and the stores it writes.")]
public sealed class AccrualClosingService(
    AccrualScheduleService schedule,
    AccrualJournalPoster poster,
    JournalPostingService posting,
    IRepository<Accrual> accruals,
    IRepository<LedgerAccount> accounts,
    IRepository<JournalEntry> entries,
    IUnitOfWork unitOfWork,
    ClosingActor actor)
{
    /// <summary>
    /// Generates the closing entries of the selected, or of every, pending item of the fiscal year. An item that already has its
    /// entry is skipped, one that cannot be posted is reported and the others go on.
    /// </summary>
    /// <param name="command">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was posted, skipped and refused, and the reversals when asked.</returns>
    /// <exception cref="EntityNotFoundException">The fiscal year does not exist.</exception>
    public Task<AccrualClosingResultDto> GenerateClosingEntriesAsync(GenerateAccrualClosingEntriesCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return GenerateClosingEntriesCoreAsync(command, cancellationToken);
    }

    /// <summary>
    /// Generates the reversal entries of the posted closing entries of the selected, or of every, accrual of the fiscal year.
    /// </summary>
    /// <param name="command">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was reversed, skipped and refused.</returns>
    /// <exception cref="EntityNotFoundException">The fiscal year does not exist.</exception>
    public Task<AccrualReversalsDto> GenerateReversalsAsync(GenerateAccrualReversalsCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return GenerateReversalsCoreAsync(command, cancellationToken);
    }

    private static bool IsWanted(HashSet<string>? wanted, AccrualItemDto item) => wanted?.Contains(item.ItemKey) ?? true;

    private static string Truncate(string text, int maxLength) => text.Length <= maxLength ? text : text[..maxLength];

    private async Task<AccrualClosingResultDto> GenerateClosingEntriesCoreAsync(GenerateAccrualClosingEntriesCommand command, CancellationToken cancellationToken)
    {
        var summary = await schedule.SummaryAsync(new AccrualSummaryFilters { FiscalYearId = command.FiscalYearId, Year = command.Year }, cancellationToken).ConfigureAwait(false);
        var cutoff = DateOnly.ParseExact(summary.CutoffDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var reversalDate = cutoff.AddDays(1);
        var wanted = command.ItemKeys is { Count: > 0 } keys
            ? keys.Select(k => k.SourceType + ":" + k.SourceLineId?.ToString("D", CultureInfo.InvariantCulture)).ToHashSet(StringComparer.Ordinal)
            : null;

        var posted = new List<ClosedAccrualDto>();
        var skipped = new List<ClosingSkipDto>();
        var failed = new List<ClosingFailureDto>();
        var postedIds = new List<Guid>();
        foreach (var item in summary.Items.Where(i => IsWanted(wanted, i)))
        {
            if (!string.Equals(item.Status, AccrualItemStatuses.Calculated, StringComparison.Ordinal))
            {
                skipped.Add(new ClosingSkipDto(item.ItemKey, AccrualErrors.AlreadyPosted));
                continue;
            }

            var balanceId = command.BalanceSheetAccounts?.GetValueOrDefault(item.AccrualType) ?? item.BalanceSheetAccountId;
            if (item.IncomeStatementAccountId is null)
            {
                failed.Add(new ClosingFailureDto(item.ItemKey, AccrualErrors.MissingIncomeAccount(item.AccrualType)));
                continue;
            }

            if (balanceId is null)
            {
                failed.Add(new ClosingFailureDto(item.ItemKey, AccrualErrors.MissingBalanceAccount(item.AccrualType)));
                continue;
            }

            try
            {
                if (await accruals.AnyAsync(a => a.SourceType == item.SourceType && a.SourceLineId == item.SourceLineId && a.CutoffDate == cutoff, cancellationToken).ConfigureAwait(false))
                {
                    skipped.Add(new ClosingSkipDto(item.ItemKey, AccrualErrors.AlreadyPosted));
                    continue;
                }

                var closed = await CloseAsync(item, item.IncomeStatementAccountId.Value, balanceId.Value, summary.FiscalYear?.Id, reversalDate, cancellationToken).ConfigureAwait(false);
                postedIds.Add(closed.AccrualId);
                posted.Add(closed);
            }
            catch (DomainException exception)
            {
                failed.Add(new ClosingFailureDto(item.ItemKey, AccrualErrors.MessageOf(exception)));
            }
        }

        var reversals = new AccrualReversalsDto([], [], []);
        if (command.AutoGenerateReversals && postedIds.Count > 0)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            reversals = await GenerateReversalsAsync(new GenerateAccrualReversalsCommand { AccrualIds = postedIds, ReversalDate = reversalDate }, cancellationToken).ConfigureAwait(false);
        }

        return new AccrualClosingResultDto(summary.CutoffDate, summary.ReversalDate, posted, skipped, failed, reversals);
    }

    private async Task<AccrualReversalsDto> GenerateReversalsCoreAsync(GenerateAccrualReversalsCommand command, CancellationToken cancellationToken)
    {
        IReadOnlyList<Accrual> candidates;
        if (command.AccrualIds is { Count: > 0 } ids)
        {
            candidates = await accruals.ListAsync(a => a.JournalEntryId != null && ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var window = await schedule.ResolveFiscalWindowAsync(command.FiscalYearId, command.Year, cancellationToken).ConfigureAwait(false);
            candidates = await accruals.ListAsync(a => a.JournalEntryId != null && a.CutoffDate >= window.Start && a.CutoffDate <= window.End, cancellationToken).ConfigureAwait(false);
        }

        var entryIds = candidates.Select(a => a.JournalEntryId!.Value).Distinct().ToList();
        var closing = entryIds.Count == 0 ? [] : (await entries.ListAsync(e => entryIds.Contains(e.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(e => e.Id);
        var reversed = new List<ReversedAccrualDto>();
        var skipped = new List<ReversalSkipDto>();
        var failed = new List<ReversalFailureDto>();
        foreach (var accrual in candidates.OrderBy(a => a.CutoffDate))
        {
            if (!closing.TryGetValue(accrual.JournalEntryId!.Value, out var entry))
            {
                skipped.Add(new ReversalSkipDto(accrual.Id, AccrualErrors.NoClosingEntry));
            }
            else if (accrual.ReversalJournalEntryId is not null || string.Equals(entry.Status, JournalStatuses.Reversed, StringComparison.Ordinal))
            {
                skipped.Add(new ReversalSkipDto(accrual.Id, AccrualErrors.ReversalAlreadyPosted));
            }
            else if (!string.Equals(entry.Status, JournalStatuses.Posted, StringComparison.Ordinal))
            {
                skipped.Add(new ReversalSkipDto(accrual.Id, AccrualErrors.ClosingNotPosted(entry.Status)));
            }
            else
            {
                await ReverseAsync(accrual, entry, command.ReversalDate ?? accrual.ReversalDate, reversed, failed, cancellationToken).ConfigureAwait(false);
            }
        }

        return new AccrualReversalsDto(reversed, skipped, failed);
    }

    private async Task ReverseAsync(Accrual accrual, JournalEntry entry, DateOnly date, List<ReversedAccrualDto> reversed, List<ReversalFailureDto> failed, CancellationToken cancellationToken)
    {
        try
        {
            var reversal = await posting.ReverseAsync(entry.Id, date, $"Opening reversal ({accrual.AccrualType})", actor.Id, cancellationToken).ConfigureAwait(false);
            accrual.MarkReversed(reversal.Entry.Id);
            accruals.Update(accrual);
            reversed.Add(new ReversedAccrualDto(accrual.Id, entry.Id, reversal.Entry.Id, reversal.Entry.EntryNumber, LedgerDateFormat.Day(date)));
        }
        catch (DomainException exception)
        {
            failed.Add(new ReversalFailureDto(accrual.Id, AccrualErrors.MessageOf(exception)));
        }
    }

    private async Task<ClosedAccrualDto> CloseAsync(AccrualItemDto item, Guid incomeId, Guid balanceId, Guid? fiscalYearId, DateOnly reversalDate, CancellationToken cancellationToken)
    {
        await AssertAccountsAsync(item.AccrualType, incomeId, balanceId, cancellationToken).ConfigureAwait(false);
        var amount = AccrualAmounts.Round2(AccrualAmounts.Parse(item.TransitoryAmount));
        if (amount <= 0m)
        {
            throw AccrualErrors.NothingToPost();
        }

        var accrual = new Accrual(
            item.AccrualType,
            Truncate(item.Description, Accrual.DescriptionMaxLength),
            decimal.Round(AccrualAmounts.Parse(item.TotalAmount), Accrual.AmountDecimals, MidpointRounding.AwayFromZero),
            DateOnly.ParseExact(item.CompetenceStartDate, "yyyy-MM-dd", CultureInfo.InvariantCulture),
            DateOnly.ParseExact(item.CompetenceEndDate, "yyyy-MM-dd", CultureInfo.InvariantCulture),
            DateOnly.ParseExact(item.CutoffDate, "yyyy-MM-dd", CultureInfo.InvariantCulture),
            item.TotalDays,
            item.TransitoryDays,
            amount,
            incomeId,
            balanceId,
            reversalDate);
        accrual.LinkSource(item.SourceType, item.SourceDocumentType, item.SourceDocumentId, item.SourceLineId, item.SourceDocumentNumber);
        accrual.Describe(fiscalYearId, item.Currency, item.CostCenterId, item.PeriodDays, AccrualAmounts.Parse(item.RecognizedAmount));
        var posted = await poster.PostAsync(accrual, cancellationToken).ConfigureAwait(false);
        accrual.LinkJournal(posted.Entry.Id);
        await accruals.AddAsync(accrual, cancellationToken).ConfigureAwait(false);
        return new ClosedAccrualDto(item.ItemKey, accrual.Id, item.AccrualType, AccrualAmounts.Text4(amount), posted.Entry.Id, posted.Entry.EntryNumber, posted.Entry.Status);
    }

    private async Task AssertAccountsAsync(string type, Guid incomeId, Guid balanceId, CancellationToken cancellationToken)
    {
        var found = (await accounts.ListAsync(a => a.Id == incomeId || a.Id == balanceId, cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var incomeTypes = AccrualTypes.IncomeAccountTypes(type);
        var balanceTypes = AccrualTypes.BalanceAccountTypes(type);
        if (!found.TryGetValue(incomeId, out var income) || !incomeTypes.Contains(income.AccountType, StringComparer.Ordinal))
        {
            throw AccrualErrors.IncomeAccountTypeError(type, incomeTypes);
        }

        if (!found.TryGetValue(balanceId, out var balance) || !balanceTypes.Contains(balance.AccountType, StringComparer.Ordinal))
        {
            throw AccrualErrors.BalanceAccountTypeError(type, balanceTypes);
        }
    }
}
