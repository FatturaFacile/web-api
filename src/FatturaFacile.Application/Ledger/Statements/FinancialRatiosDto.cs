// <copyright file="FinancialRatiosDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// The financial ratios of a fiscal year (Laravel "FinancialAnalysisController@ratios"). Every figure is text with four decimals; a
/// ratio whose denominator is zero is <see langword="null"/>.
/// </summary>
/// <param name="FiscalYearId">The fiscal year.</param>
/// <param name="From">The first day of the year.</param>
/// <param name="To">The last day of the year.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="Amounts">The amounts the ratios are made of: revenue, gross_profit, net_income, current_assets, current_liabilities, working_capital, total_assets, total_debt and equity.</param>
/// <param name="Liquidity">current_ratio, quick_ratio and cash_ratio.</param>
/// <param name="Profitability">gross_margin, net_margin, return_on_equity and return_on_assets.</param>
/// <param name="Leverage">debt_to_equity and equity_ratio.</param>
/// <param name="Efficiency">asset_turnover, receivable_days and inventory_days.</param>
public sealed record FinancialRatiosDto(
    Guid FiscalYearId,
    string From,
    string To,
    string Currency,
    IReadOnlyDictionary<string, string> Amounts,
    IReadOnlyDictionary<string, string?> Liquidity,
    IReadOnlyDictionary<string, string?> Profitability,
    IReadOnlyDictionary<string, string?> Leverage,
    IReadOnlyDictionary<string, string?> Efficiency);
