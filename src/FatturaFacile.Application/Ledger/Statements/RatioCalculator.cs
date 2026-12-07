// <copyright file="RatioCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Computes the liquidity, profitability, leverage and efficiency ratios from the figures of a fiscal year.
/// </summary>
public static class RatioCalculator
{
    /// <summary>
    /// Builds the ratios of a fiscal year.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year.</param>
    /// <param name="from">The first day of the year.</param>
    /// <param name="to">The last day of the year.</param>
    /// <param name="currency">The accounting currency.</param>
    /// <param name="inputs">The figures.</param>
    /// <returns>The ratios.</returns>
    public static FinancialRatiosDto Build(Guid fiscalYearId, DateOnly from, DateOnly to, string currency, RatioInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(currency);
        ArgumentNullException.ThrowIfNull(inputs);
        var currentAssets = inputs.Cash + inputs.Receivables + inputs.Inventory + inputs.OtherCurrentAssets;
        var debt = inputs.CurrentLiabilities + inputs.NonCurrentLiabilities;
        var amounts = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["revenue"] = AccrualAmounts.Text4(inputs.Revenue),
            ["gross_profit"] = AccrualAmounts.Text4(inputs.Revenue - inputs.CostOfGoodsSold),
            ["net_income"] = AccrualAmounts.Text4(inputs.NetIncome),
            ["current_assets"] = AccrualAmounts.Text4(currentAssets),
            ["current_liabilities"] = AccrualAmounts.Text4(inputs.CurrentLiabilities),
            ["working_capital"] = AccrualAmounts.Text4(currentAssets - inputs.CurrentLiabilities),
            ["total_assets"] = AccrualAmounts.Text4(inputs.TotalAssets),
            ["total_debt"] = AccrualAmounts.Text4(debt),
            ["equity"] = AccrualAmounts.Text4(inputs.Equity),
        };
        var liquidity = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["current_ratio"] = Ratio(currentAssets, inputs.CurrentLiabilities),
            ["quick_ratio"] = Ratio(inputs.Cash + inputs.Receivables, inputs.CurrentLiabilities),
            ["cash_ratio"] = Ratio(inputs.Cash, inputs.CurrentLiabilities),
        };
        var profitability = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["gross_margin"] = Ratio(inputs.Revenue - inputs.CostOfGoodsSold, inputs.Revenue),
            ["net_margin"] = Ratio(inputs.NetIncome, inputs.Revenue),
            ["return_on_equity"] = Ratio(inputs.NetIncome, inputs.Equity),
            ["return_on_assets"] = Ratio(inputs.NetIncome, inputs.TotalAssets),
        };
        var leverage = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["debt_to_equity"] = Ratio(debt, inputs.Equity),
            ["equity_ratio"] = Ratio(inputs.Equity, inputs.TotalAssets),
        };
        var efficiency = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["asset_turnover"] = Ratio(inputs.Revenue, inputs.TotalAssets),
            ["receivable_days"] = Ratio(inputs.Receivables * inputs.Days, inputs.Revenue),
            ["inventory_days"] = Ratio(inputs.Inventory * inputs.Days, inputs.CostOfGoodsSold),
        };
        return new FinancialRatiosDto(fiscalYearId, LedgerDateFormat.Day(from), LedgerDateFormat.Day(to), currency, amounts, liquidity, profitability, leverage, efficiency);
    }

    private static string? Ratio(decimal numerator, decimal denominator) =>
        denominator == 0m ? null : AccrualAmounts.Text4(decimal.Round(numerator / denominator, 4, MidpointRounding.AwayFromZero));
}
