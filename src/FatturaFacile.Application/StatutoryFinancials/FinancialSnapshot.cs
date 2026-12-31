// <copyright file="FinancialSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The figures the ratios are computed from.</summary>
/// <param name="Values">The figures by name.</param>
public sealed record FinancialSnapshot(IReadOnlyDictionary<string, decimal> Values)
{
    /// <summary>Gets a figure, zero when the jurisdiction has none.</summary>
    /// <param name="key">The name.</param>
    /// <returns>The figure.</returns>
    public decimal this[string key] => Values.Of(key);

    /// <summary>Applies the simulation parameters.</summary>
    /// <param name="whatIf">The parameters.</param>
    /// <returns>The simulated figures.</returns>
    public FinancialSnapshot Simulate(WhatIf whatIf)
    {
        ArgumentNullException.ThrowIfNull(whatIf);
        var values = new Dictionary<string, decimal>(Values, StringComparer.Ordinal);
        if (whatIf.EbitdaChangePercent is { } ebitdaChange)
        {
            var delta = (this["ebit"] + this["depreciation"]) * ebitdaChange / 100m;
            values["ebit"] = this["ebit"] + delta;
            values["net_profit"] = this["net_profit"] + delta;
            values["expected_cash_flow_6m"] = this["expected_cash_flow_6m"] * (1m + (ebitdaChange / 100m));
        }

        if (whatIf.RevenueChangePercent is { } revenueChange)
        {
            values["revenue"] = this["revenue"] * (1m + (revenueChange / 100m));
        }

        if (whatIf.DebtServiceChangePercent is { } serviceChange)
        {
            values["debt_service_6m"] = this["debt_service_6m"] * (1m + (serviceChange / 100m));
        }

        if (whatIf.ExtraLiquidity is { } extra)
        {
            values["opening_liquidity"] = this["opening_liquidity"] + extra;
        }

        values["expected_cash_flow_6m"] = whatIf.ExpectedCashFlowSixMonths ?? values.Of("expected_cash_flow_6m");
        values["debt_service_6m"] = whatIf.DebtServiceSixMonths ?? values.Of("debt_service_6m");
        values["opening_liquidity"] = whatIf.OpeningLiquidity ?? values.Of("opening_liquidity");
        return new FinancialSnapshot(values);
    }
}
