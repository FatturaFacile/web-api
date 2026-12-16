// <copyright file="AlertConditions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Forecast;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>
/// The early-warning conditions of the baseline forecast (Laravel "AlertService::conditions"): a negative projected bank balance
/// (or one below the minimum liquidity), a DSCR below its thresholds, a capital loss and a leverage breach. The covenants of the
/// loan agreements are not read: the loan agreements are not migrated yet.
/// </summary>
public static class AlertConditions
{
    /// <summary>Lists the conditions that hold.</summary>
    /// <param name="core">The baseline computation.</param>
    /// <returns>The conditions.</returns>
    public static IReadOnlyList<AlertCondition> Of(ForecastCore core)
    {
        ArgumentNullException.ThrowIfNull(core);
        var indicators = core.BaselineIndicators;
        var currency = core.Currency;
        List<AlertCondition> conditions = [];
        var liquidity = indicators.Liquidity;
        if (string.Equals(liquidity.Status, "negative", StringComparison.Ordinal))
        {
            var negative = core.Baseline.Dto.NegativeBalance!;
            conditions.Add(Condition("negative_balance", "negative_balance", "critical", "lpApi.alert.negative_balance.title", "lpApi.alert.negative_balance.message", new Dictionary<string, string>(StringComparer.Ordinal) { ["date"] = negative.FirstDate, ["amount"] = negative.MinBalance, ["min_date"] = negative.MinDate, ["currency"] = currency }));
        }
        else if (string.Equals(liquidity.Status, "watch", StringComparison.Ordinal))
        {
            conditions.Add(Condition("negative_balance", "negative_balance", "warning", "lpApi.alert.minimum_liquidity.title", "lpApi.alert.minimum_liquidity.message", new Dictionary<string, string>(StringComparer.Ordinal) { ["minimum"] = liquidity.MinimumBalance, ["amount"] = liquidity.LowestBalance ?? "-", ["currency"] = currency }));
        }

        var dscr = indicators.Dscr;
        if (IsAny(dscr.Status, "critical", "warning"))
        {
            var critical = string.Equals(dscr.Status, "critical", StringComparison.Ordinal);
            conditions.Add(Condition("dscr_below_threshold", "dscr", critical ? "critical" : "warning", "lpApi.alert.dscr.title", "lpApi.alert.dscr.message", new Dictionary<string, string>(StringComparer.Ordinal) { ["value"] = dscr.Value ?? "-", ["threshold"] = critical ? dscr.Thresholds.Critical : dscr.Thresholds.Warning, ["operating_cash_flow"] = dscr.OperatingCashFlow, ["debt_service"] = dscr.DebtService.Total, ["currency"] = currency }));
        }

        var capital = indicators.Capital;
        if (capital.Configured && !string.Equals(capital.Status, "ok", StringComparison.Ordinal))
        {
            var watch = string.Equals(capital.Status, "watch", StringComparison.Ordinal);
            conditions.Add(Condition("capital_loss", "capital", watch ? "warning" : "critical", "lpApi.alert.capital.title", "lpApi.alert.capital." + capital.Status, new Dictionary<string, string>(StringComparer.Ordinal) { ["regime"] = capital.Regime, ["net_equity"] = capital.NetEquity, ["share_capital"] = capital.ShareCapital ?? "-", ["half_capital"] = capital.HalfCapital ?? "-", ["currency"] = currency }));
        }

        var pfn = indicators.Pfn;
        if (IsAny(pfn.Status, "breach", "watch"))
        {
            var breach = string.Equals(pfn.Status, "breach", StringComparison.Ordinal);
            conditions.Add(Condition("pfn_leverage", "pfn", breach ? "critical" : "warning", "lpApi.alert.pfn.title", "lpApi.alert.pfn.message", new Dictionary<string, string>(StringComparer.Ordinal) { ["pfn"] = pfn.Pfn, ["ebitda"] = pfn.Ebitda, ["ratio"] = pfn.PfnEbitda ?? "-", ["max_ratio"] = pfn.MaxRatio, ["currency"] = currency }));
        }

        return conditions;
    }

    private static bool IsAny(string value, string first, string second) =>
        string.Equals(value, first, StringComparison.Ordinal) || string.Equals(value, second, StringComparison.Ordinal);

    private static AlertCondition Condition(string type, string key, string severity, string title, string message, Dictionary<string, string> values) =>
        new(type, key, severity, title, message, values);
}
