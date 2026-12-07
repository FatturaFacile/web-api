// <copyright file="AccountLedgerReportService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Builds the ledger card of an account (Laravel "LedgerReportService::accountLedger"). The opening balance is built from every earlier
/// posting; the running balance covers the whole range, so a page after the first continues where the previous one stopped.
/// </summary>
/// <param name="reader">The postings reader.</param>
/// <param name="currency">The accounting currency.</param>
public sealed class AccountLedgerReportService(LedgerReportReader reader, AccountingCurrency currency)
{
    /// <summary>
    /// Builds the ledger card of an account.
    /// </summary>
    /// <param name="account">The account.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The size of a page.</param>
    /// <param name="filter">The book and dimensions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<AccountLedgerReportDto> BuildAsync(LedgerAccount account, DateOnly from, DateOnly to, int page, int perPage, ReportFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(filter);
        return BuildCoreAsync(account, from, to, page, perPage, filter, cancellationToken);
    }

    private async Task<AccountLedgerReportDto> BuildCoreAsync(LedgerAccount account, DateOnly from, DateOnly to, int page, int perPage, ReportFilter filter, CancellationToken cancellationToken)
    {
        var before = from > DateOnly.MinValue
            ? await reader.LinesAsync(account.Id, DateOnly.MinValue, from.AddDays(-1), filter, cancellationToken).ConfigureAwait(false)
            : [];
        var period = await reader.LinesAsync(account.Id, from, to, filter, cancellationToken).ConfigureAwait(false);
        var opening = before.Sum(l => l.Debit - l.Credit);
        var running = opening;
        var rows = new List<AccountLedgerLineDto>(period.Count);
        foreach (var line in period)
        {
            running += line.Debit - line.Credit;
            rows.Add(new AccountLedgerLineDto(
                line.JournalEntryId,
                LedgerDateFormat.Day(line.PostingDate),
                line.EntryNumber,
                line.JournalNumber,
                line.Description,
                AccrualAmounts.Text4(line.Debit),
                AccrualAmounts.Text4(line.Credit),
                AccrualAmounts.Text4(running)));
        }

        var code = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        return new AccountLedgerReportDto(
            account.Id,
            account.AccountCode,
            account.Name,
            account.AccountType,
            filter.LedgerType,
            code,
            LedgerDateFormat.Day(from),
            LedgerDateFormat.Day(to),
            AccrualAmounts.Text4(opening),
            AccrualAmounts.Text4(period.Sum(l => l.Debit)),
            AccrualAmounts.Text4(period.Sum(l => l.Credit)),
            AccrualAmounts.Text4(running),
            page,
            perPage,
            rows.Count,
            [.. rows.Skip((page - 1) * perPage).Take(perPage)]);
    }
}
