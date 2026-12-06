// <copyright file="AccrualScheduleService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Aggregates every multi-period transitory item (sales invoice lines, supplier invoice lines, manual journal lines carrying
/// competence dates, and the standalone accruals) for a fiscal year and joins them with their closing and reversal entries
/// (Laravel "AccrualScheduleService").
/// </summary>
/// <param name="years">The fiscal year repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="accruals">The accrual repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="sources">The reader of the lines that carry competence dates.</param>
/// <param name="postingAccounts">The default posting accounts.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="calendar">The calendar of the tenant.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the schedule: the sources, the accounts and the entries it joins.")]
public sealed class AccrualScheduleService(
    IRepository<FiscalYear> years,
    IRepository<LedgerAccount> accounts,
    IRepository<Accrual> accruals,
    IRepository<JournalEntry> entries,
    AccrualSourceReader sources,
    LedgerPostingAccounts postingAccounts,
    AccountingCurrency currency,
    ITenantCalendar calendar)
{
    /// <summary>
    /// Resolves the fiscal window from a fiscal year, a year code, or the current calendar year.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year, if any.</param>
    /// <param name="year">The year code, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The window.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The fiscal year does not exist.</exception>
    public async Task<AccrualFiscalWindow> ResolveFiscalWindowAsync(Guid? fiscalYearId, int? year, CancellationToken cancellationToken)
    {
        FiscalYear? found;
        if (fiscalYearId is { } id)
        {
            found = await years.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();
        }
        else if (year is { } code)
        {
            found = await ByCodeAsync(code, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var current = (await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)).Year;
            found = await ByCodeAsync(current, cancellationToken).ConfigureAwait(false)
                ?? (await years.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).OrderByDescending(y => y.StartDate).FirstOrDefault();
        }

        if (found is not null)
        {
            return new AccrualFiscalWindow(found, found.YearCode, found.StartDate, found.EndDate);
        }

        var target = year ?? (await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)).Year;
        return new AccrualFiscalWindow(FiscalYear: null, target.ToString(CultureInfo.InvariantCulture), new DateOnly(target, 1, 1), new DateOnly(target, 12, 31));
    }

    /// <summary>
    /// Builds the full year-end schedule: the totals over every item of the year, and the items after the filters.
    /// </summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The schedule.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The fiscal year does not exist.</exception>
    public Task<AccrualSummaryDto> SummaryAsync(AccrualSummaryFilters filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return SummaryCoreAsync(filters, cancellationToken);
    }

    private static AccrualKpisDto Kpis(IReadOnlyList<AccrualItemDto> items)
    {
        decimal Total(string type) => AccrualAmounts.Round2(items.Where(i => string.Equals(i.AccrualType, type, StringComparison.Ordinal)).Sum(i => AccrualAmounts.Parse(i.TransitoryAmount)));
        var closing = items.Count(i => !string.Equals(i.Status, AccrualItemStatuses.Calculated, StringComparison.Ordinal));
        var reversed = items.Count(i => string.Equals(i.Status, AccrualItemStatuses.ReversalPosted, StringComparison.Ordinal));
        return new AccrualKpisDto(
            AccrualAmounts.Text(Total(AccrualTypes.PrepaidExpense)),
            AccrualAmounts.Text(Total(AccrualTypes.DeferredRevenue)),
            AccrualAmounts.Text(Total(AccrualTypes.AccruedRevenue)),
            AccrualAmounts.Text(Total(AccrualTypes.AccruedExpense)),
            AccrualAmounts.Text(AccrualAmounts.Round2(items.Sum(i => AccrualAmounts.Parse(i.RecognizedAmount)))),
            AccrualAmounts.Text(AccrualAmounts.Round2(items.Sum(i => AccrualAmounts.Parse(i.TransitoryAmount)))),
            items.Count(i => string.Equals(i.Status, AccrualItemStatuses.Calculated, StringComparison.Ordinal)),
            closing,
            closing - reversed,
            reversed);
    }

    private static string DefaultIncomeRole(string direction) =>
        string.Equals(direction, "revenue", StringComparison.Ordinal) ? PostingAccountRoles.SalesRevenue : PostingAccountRoles.PurchaseExpense;

    private static bool Differs(string? filter, string value) => !string.IsNullOrEmpty(filter) && !string.Equals(filter, value, StringComparison.Ordinal);

    private static List<AccrualItemDto> ApplyFilters(IReadOnlyList<AccrualItemDto> items, AccrualSummaryFilters filters)
    {
        var search = string.IsNullOrWhiteSpace(filters.Search) ? null : filters.Search.Trim().ToLowerInvariant();
        var from = filters.CompetenceFrom is { } f ? LedgerDateFormat.Day(f) : null;
        var to = filters.CompetenceTo is { } t ? LedgerDateFormat.Day(t) : null;
        return [.. items.Where(item => Matches(item, filters, from, to, search))];
    }

    private static bool Matches(AccrualItemDto item, AccrualSummaryFilters filters, string? from, string? to, string? search)
    {
        if (Differs(filters.AccrualType, item.AccrualType) || Differs(filters.SourceType, item.SourceType) || Differs(filters.Status, item.Status))
        {
            return false;
        }

        if (filters.AccountId is { } account && item.IncomeStatementAccountId != account && item.BalanceSheetAccountId != account)
        {
            return false;
        }

        var endsBefore = from is not null && string.CompareOrdinal(item.CompetenceEndDate, from) < 0;
        var startsAfter = to is not null && string.CompareOrdinal(item.CompetenceStartDate, to) > 0;
        return !endsBefore && !startsAfter && (search is null || Haystack(item).Contains(search, StringComparison.Ordinal));
    }

    private static string Haystack(AccrualItemDto item) =>
        string.Join(
            ' ',
            new[] { item.Description, item.SourceDocumentNumber, item.IncomeStatementAccountCode, item.IncomeStatementAccountName, item.BalanceSheetAccountCode, item.BalanceSheetAccountName }
                .Where(text => !string.IsNullOrEmpty(text)))
            .ToLowerInvariant();

    private static string StatusOf(bool reversed, bool closed) =>
        (reversed, closed) switch
        {
            (true, _) => AccrualItemStatuses.ReversalPosted,
            (false, true) => AccrualItemStatuses.ClosingPosted,
            _ => AccrualItemStatuses.Calculated,
        };

    private static decimal RecognizedOf(Accrual accrual, decimal total, decimal transitory)
    {
        var computed = AccrualTypes.IsDeferral(accrual.AccrualType) ? AccrualAmounts.Round2(total - transitory) : transitory;
        return accrual.RecognizedAmount is { } stored ? AccrualAmounts.Round2(stored) : computed;
    }

    private static AccrualItemDto Row(
        ScheduleContext context,
        IReadOnlyDictionary<Guid, JournalEntry> journals,
        RowSource source,
        AccrualCalculation calculation,
        LedgerAccount? incomeAccount,
        LedgerAccount? defaultBalanceAccount,
        Accrual? persisted)
    {
        var closing = persisted?.JournalEntryId is { } closingId ? journals.GetValueOrDefault(closingId) : null;
        var reversal = persisted?.ReversalJournalEntryId is { } reversalId ? journals.GetValueOrDefault(reversalId) : null;
        var closingReversed = closing is not null && string.Equals(closing.Status, JournalStatuses.Reversed, StringComparison.Ordinal);
        if (reversal is null && closingReversed && closing!.ReversalJournalEntryId is { } linked)
        {
            reversal = journals.GetValueOrDefault(linked);
        }

        var balance = persisted is not null ? context.Accounts.GetValueOrDefault(persisted.BalanceSheetAccountId) : defaultBalanceAccount;
        var resolvedIncome = persisted is not null ? context.Accounts.GetValueOrDefault(persisted.IncomeStatementAccountId) ?? incomeAccount : incomeAccount;
        var status = StatusOf(reversal is not null || closingReversed, persisted?.JournalEntryId is not null);
        return new AccrualItemDto(
            source.SourceType + ":" + source.SourceLineId.ToString("D", CultureInfo.InvariantCulture),
            persisted?.Id,
            calculation.AccrualType ?? string.Empty,
            source.SourceType,
            source.SourceDocumentType,
            source.SourceDocumentId,
            source.SourceLineId,
            source.SourceDocumentNumber,
            source.DocumentDate,
            source.Description,
            source.Currency,
            calculation.CoverageStart,
            calculation.CoverageEnd,
            calculation.CutoffDate,
            calculation.ReversalDate,
            calculation.TotalDays,
            calculation.PeriodDays,
            calculation.TransitoryDays,
            calculation.TotalAmount,
            calculation.RecognizedAmount,
            calculation.TransitoryAmount,
            resolvedIncome?.Id,
            resolvedIncome?.AccountCode,
            resolvedIncome?.Name,
            balance?.Id,
            balance?.AccountCode,
            balance?.Name,
            source.CostCenterId,
            status,
            closing?.Id ?? persisted?.JournalEntryId,
            closing?.EntryNumber,
            closing is null ? null : LedgerDateFormat.Day(closing.PostingDate),
            closing?.Status,
            reversal?.Id,
            reversal?.EntryNumber,
            reversal is null ? null : LedgerDateFormat.Day(reversal.PostingDate),
            calculation.YearlySchedule);
    }

    private static AccrualItemDto ManualRow(ScheduleContext context, IReadOnlyDictionary<Guid, JournalEntry> journals, Accrual accrual)
    {
        var window = context.Window;
        var total = AccrualAmounts.Round2(accrual.TotalAmount);
        var transitory = AccrualAmounts.Round2(accrual.Amount);
        var periodDays = accrual.PeriodDays ?? AccrualCalculator.OverlapDays(accrual.CoverageStart, accrual.CoverageEnd, window.Start, accrual.CutoffDate);
        var recognized = RecognizedOf(accrual, total, transitory);
        var calculation = new AccrualCalculation(
            accrual.AccrualType,
            AccrualAmounts.Text(total),
            LedgerDateFormat.Day(accrual.CoverageStart),
            LedgerDateFormat.Day(accrual.CoverageEnd),
            LedgerDateFormat.Day(accrual.CutoffDate),
            LedgerDateFormat.Day(accrual.ReversalDate),
            accrual.CoverageDays,
            periodDays,
            accrual.AccruedDays,
            AccrualAmounts.Text(recognized),
            AccrualAmounts.Text(transitory),
            []);
        return Row(
            context,
            journals,
            new RowSource(
                AccrualSourceTypes.Manual,
                SourceDocumentType: null,
                SourceDocumentId: null,
                accrual.Id,
                accrual.SourceDocumentNumber,
                LedgerDateFormat.Day(accrual.CutoffDate),
                accrual.Description,
                accrual.Currency ?? context.Currency,
                accrual.CostCenterId),
            calculation,
            context.Accounts.GetValueOrDefault(accrual.IncomeStatementAccountId),
            context.Accounts.GetValueOrDefault(accrual.BalanceSheetAccountId),
            accrual);
    }

    private async Task<AccrualSummaryDto> SummaryCoreAsync(AccrualSummaryFilters filters, CancellationToken cancellationToken)
    {
        var window = await ResolveFiscalWindowAsync(filters.FiscalYearId, filters.Year, cancellationToken).ConfigureAwait(false);
        var accountingCurrency = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var context = new ScheduleContext(
            window,
            accountingCurrency,
            (await accounts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id),
            await postingAccounts.AllAsync(cancellationToken).ConfigureAwait(false));

        var stored = (await accruals.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .OrderByDescending(a => a.CutoffDate)
            .ThenByDescending(a => a.CreatedAt)
            .ToList();
        var bySource = new Dictionary<string, Accrual>(StringComparer.Ordinal);
        var manual = new List<Accrual>();
        foreach (var accrual in stored)
        {
            if (!string.Equals(accrual.SourceType, AccrualSourceTypes.Manual, StringComparison.Ordinal) && accrual.SourceLineId is { } lineId && accrual.CutoffDate == window.End)
            {
                bySource[accrual.SourceType + ":" + lineId.ToString("D", CultureInfo.InvariantCulture)] = accrual;
            }
            else if (string.Equals(accrual.SourceType, AccrualSourceTypes.Manual, StringComparison.Ordinal) && accrual.CutoffDate >= window.Start && accrual.CutoffDate <= window.End)
            {
                manual.Add(accrual);
            }
        }

        var journals = await LoadEntriesAsync([.. bySource.Values, .. manual], cancellationToken).ConfigureAwait(false);
        var items = new List<AccrualItemDto>();
        foreach (var line in await sources.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            var calculation = AccrualCalculator.Calculate(line.Amount, line.CompetenceStart, line.CompetenceEnd, window.Start, window.End, line.DocumentDate, line.Direction);
            if (calculation.AccrualType is null || AccrualAmounts.Parse(calculation.TransitoryAmount) <= 0m)
            {
                continue;
            }

            var income = line.AccountId is { } accountId
                ? context.Accounts.GetValueOrDefault(accountId)
                : context.Default(DefaultIncomeRole(line.Direction));
            items.Add(Row(
                context,
                journals,
                new RowSource(line.SourceType, line.SourceDocumentType, line.SourceDocumentId, line.SourceLineId, line.SourceDocumentNumber, LedgerDateFormat.Day(line.DocumentDate), line.Description, accountingCurrency, line.CostCenterId),
                calculation,
                income,
                context.Default(calculation.AccrualType),
                bySource.GetValueOrDefault(line.SourceType + ":" + line.SourceLineId.ToString("D", CultureInfo.InvariantCulture))));
        }

        foreach (var accrual in manual)
        {
            items.Add(ManualRow(context, journals, accrual));
        }

        return new AccrualSummaryDto(
            window.FiscalYear is { } year ? new AccrualFiscalYearDto(year.Id, year.YearCode, LedgerDateFormat.Day(window.Start), LedgerDateFormat.Day(window.End), year.Status) : null,
            window.YearLabel,
            LedgerDateFormat.Day(window.End),
            LedgerDateFormat.Day(window.End.AddDays(1)),
            accountingCurrency,
            Kpis(items),
            ApplyFilters(items, filters));
    }

    private async Task<FiscalYear?> ByCodeAsync(int code, CancellationToken cancellationToken)
    {
        var text = code.ToString(CultureInfo.InvariantCulture);
        return (await years.ListAsync(y => y.YearCode == text, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
    }

    private async Task<Dictionary<Guid, JournalEntry>> LoadEntriesAsync(IReadOnlyList<Accrual> stored, CancellationToken cancellationToken)
    {
        var ids = stored.SelectMany(a => new[] { a.JournalEntryId, a.ReversalJournalEntryId }).OfType<Guid>().Distinct().ToList();
        var loaded = ids.Count == 0 ? [] : await entries.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false);
        var linked = loaded.Where(e => string.Equals(e.Status, JournalStatuses.Reversed, StringComparison.Ordinal)).Select(e => e.ReversalJournalEntryId).OfType<Guid>().Except(ids).Distinct().ToList();
        var extra = linked.Count == 0 ? [] : await entries.ListAsync(e => linked.Contains(e.Id), cancellationToken).ConfigureAwait(false);
        return loaded.Concat(extra).ToDictionary(e => e.Id);
    }

    private sealed record RowSource(
        string SourceType,
        string? SourceDocumentType,
        Guid? SourceDocumentId,
        Guid SourceLineId,
        string? SourceDocumentNumber,
        string? DocumentDate,
        string Description,
        string Currency,
        Guid? CostCenterId);

    private sealed record ScheduleContext(
        AccrualFiscalWindow Window,
        string Currency,
        IReadOnlyDictionary<Guid, LedgerAccount> Accounts,
        IReadOnlyDictionary<string, LedgerAccount> Defaults)
    {
        public LedgerAccount? Default(string role) => Defaults.GetValueOrDefault(role);
    }
}
