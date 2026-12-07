// <copyright file="AccountLedgerReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The ledger card of one account (Laravel "LedgerReportService::accountLedger"): the opening balance, the postings of a range of dates
/// with their running balance, paged, and the closing balance.
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="Ledger">The book.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="OpeningBalance">The balance before the range (debit less credit), with four decimals.</param>
/// <param name="TotalDebit">The debit of the whole range, with four decimals.</param>
/// <param name="TotalCredit">The credit of the whole range, with four decimals.</param>
/// <param name="ClosingBalance">The balance at the end of the range, with four decimals.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The size of a page.</param>
/// <param name="Total">The number of postings of the whole range.</param>
/// <param name="Lines">The postings of the page.</param>
public sealed record AccountLedgerReportDto(
    Guid AccountId,
    string AccountCode,
    string AccountName,
    string AccountType,
    string Ledger,
    string Currency,
    string From,
    string To,
    string OpeningBalance,
    string TotalDebit,
    string TotalCredit,
    string ClosingBalance,
    int Page,
    int PerPage,
    int Total,
    IReadOnlyList<AccountLedgerLineDto> Lines);
