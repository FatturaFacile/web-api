// <copyright file="TrialBalanceReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The trial balance (Laravel "LedgerReportService::trialBalance" and "twoColumnTrialBalance"): the postings of a range of dates
/// and the closing balance of every account, optionally next to a second range.
/// </summary>
/// <param name="Ledger">The book.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="PresentationCurrency">The currency of the amounts.</param>
/// <param name="PresentationRate">The rate of the presentation currency with six decimals; <see langword="null"/> when nothing is translated.</param>
/// <param name="Columns">The layout: 4 (movements and balances) or 2 (balances only).</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Rows">The accounts that have a movement or a balance, by account code.</param>
/// <param name="Totals">The totals.</param>
/// <param name="IsBalanced">Whether the debit balances equal the credit balances.</param>
/// <param name="Comparison">The comparison range, if one was asked for.</param>
public sealed record TrialBalanceReportDto(
    string Ledger,
    string Currency,
    string PresentationCurrency,
    string? PresentationRate,
    int Columns,
    string From,
    string To,
    IReadOnlyList<TrialBalanceRowDto> Rows,
    TrialBalanceTotalsDto Totals,
    bool IsBalanced,
    TrialBalanceSectionDto? Comparison);
