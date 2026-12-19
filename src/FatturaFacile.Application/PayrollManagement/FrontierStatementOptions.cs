// <copyright file="FrontierStatementOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The year, the optional exchange rate and the optional other Italian income of the Art. 165 statement and of the payslip breakdown.</summary>
/// <param name="Year">The calendar year, the current year when it is missing.</param>
/// <param name="ExchangeRate">The CHF/EUR rate, with at most six decimals.</param>
/// <param name="OtherIncomeEur">The other Italian income in euro, with at most two decimals.</param>
public sealed record FrontierStatementOptions(int? Year, decimal? ExchangeRate, decimal? OtherIncomeEur)
{
    /// <summary>Gets the other income, zero when it is missing.</summary>
    public decimal OtherIncomeOrZero => OtherIncomeEur ?? 0m;
}
