// <copyright file="ComparativeStatementsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// The income statement and the balance sheet of a fiscal year next to those of the year before (Laravel
/// "FinancialAnalysisController@comparative"). Without a previous year the comparison columns are empty.
/// </summary>
/// <param name="FiscalYearId">The fiscal year.</param>
/// <param name="YearCode">The code of the year.</param>
/// <param name="PreviousFiscalYearId">The year that ended last before this one began; <see langword="null"/> when there is none.</param>
/// <param name="PreviousYearCode">The code of the previous year.</param>
/// <param name="IncomeStatement">The income statement of the year, compared with the previous year.</param>
/// <param name="BalanceSheet">The balance sheet at the end of the year, compared with the end of the previous year.</param>
public sealed record ComparativeStatementsDto(
    Guid FiscalYearId,
    string YearCode,
    Guid? PreviousFiscalYearId,
    string? PreviousYearCode,
    IncomeStatementReportDto IncomeStatement,
    BalanceSheetReportDto BalanceSheet);
