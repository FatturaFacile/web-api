// <copyright file="IncomeStatementReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The income statement of a range of dates (Laravel "LedgerReportService::incomeStatement"): revenue, cost of goods sold and expenses,
/// the gross profit and the net income, optionally next to a second range.
/// </summary>
/// <param name="Ledger">The book.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="PresentationCurrency">The currency of the amounts.</param>
/// <param name="PresentationRate">The rate of the presentation currency with six decimals; <see langword="null"/> when nothing is translated.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="CompareFrom">The first day of the comparison range.</param>
/// <param name="CompareTo">The last day of the comparison range.</param>
/// <param name="Revenue">The revenue accounts.</param>
/// <param name="CostOfGoodsSold">The cost of goods sold accounts.</param>
/// <param name="Expenses">The expense accounts.</param>
/// <param name="GrossProfit">The revenue less the cost of goods sold, with four decimals.</param>
/// <param name="NetIncome">The gross profit less the expenses, with four decimals.</param>
/// <param name="CompareGrossProfit">The gross profit of the comparison range; <see langword="null"/> without a comparison.</param>
/// <param name="CompareNetIncome">The net income of the comparison range; <see langword="null"/> without a comparison.</param>
public sealed record IncomeStatementReportDto(
    string Ledger,
    string Currency,
    string PresentationCurrency,
    string? PresentationRate,
    string From,
    string To,
    string? CompareFrom,
    string? CompareTo,
    StatementSectionDto Revenue,
    StatementSectionDto CostOfGoodsSold,
    StatementSectionDto Expenses,
    string GrossProfit,
    string NetIncome,
    string? CompareGrossProfit,
    string? CompareNetIncome);
