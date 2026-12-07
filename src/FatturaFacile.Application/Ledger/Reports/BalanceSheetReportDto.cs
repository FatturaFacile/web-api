// <copyright file="BalanceSheetReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The balance sheet at a date (Laravel "LedgerReportService::balanceSheet"): assets, liabilities and equity, with the result of the
/// year that is not closed yet, optionally next to a second date.
/// </summary>
/// <param name="Ledger">The book.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="PresentationCurrency">The currency of the amounts.</param>
/// <param name="PresentationRate">The rate of the presentation currency with six decimals; <see langword="null"/> when nothing is translated.</param>
/// <param name="AsOf">The date of the balance sheet.</param>
/// <param name="CompareAsOf">The date of the comparison.</param>
/// <param name="Assets">The asset and work in progress accounts.</param>
/// <param name="Liabilities">The liability accounts.</param>
/// <param name="Equity">The equity accounts.</param>
/// <param name="CurrentResult">The result of the income statement accounts that is not closed to equity yet, with four decimals.</param>
/// <param name="CompareCurrentResult">The same at the comparison date; <see langword="null"/> without a comparison.</param>
/// <param name="TotalAssets">The total assets with four decimals.</param>
/// <param name="TotalLiabilitiesAndEquity">The liabilities, equity and current result with four decimals.</param>
/// <param name="CompareTotalAssets">The total assets at the comparison date; <see langword="null"/> without a comparison.</param>
/// <param name="CompareTotalLiabilitiesAndEquity">The liabilities, equity and current result at the comparison date; <see langword="null"/> without a comparison.</param>
/// <param name="IsBalanced">Whether the assets equal the liabilities and equity.</param>
public sealed record BalanceSheetReportDto(
    string Ledger,
    string Currency,
    string PresentationCurrency,
    string? PresentationRate,
    string AsOf,
    string? CompareAsOf,
    StatementSectionDto Assets,
    StatementSectionDto Liabilities,
    StatementSectionDto Equity,
    string CurrentResult,
    string? CompareCurrentResult,
    string TotalAssets,
    string TotalLiabilitiesAndEquity,
    string? CompareTotalAssets,
    string? CompareTotalLiabilitiesAndEquity,
    bool IsBalanced);
