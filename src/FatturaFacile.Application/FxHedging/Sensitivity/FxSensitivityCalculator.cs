// <copyright file="FxSensitivityCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;

namespace FatturaFacile.Application.FxHedging.Sensitivity;

/// <summary>
/// The sensitivity of the result to a move of foreign currencies against the reporting currency (Laravel "SensitivityCalculator"). A shock of +5 for
/// EUR means EUR appreciates by 5% against the reporting currency. Per currency: the result of the open exposure without hedges and with them, and the
/// effect on the gross margin of the last twelve months (its foreign currency component, reduced by the hedge ratio).
/// </summary>
public static class FxSensitivityCalculator
{
    private const decimal Percent = 100m;

    /// <summary>Simulates the shocks.</summary>
    /// <param name="positions">The positions, by currency.</param>
    /// <param name="shocks">The shocks in percent, by currency; a currency without a shock is not moved.</param>
    /// <param name="grossMarginBase">The gross margin of the last twelve months in the reporting currency.</param>
    /// <returns>The effect per currency and the totals.</returns>
    public static (IReadOnlyDictionary<string, SensitivityCurrencyDto> Currencies, SensitivityTotalsDto Totals) Simulate(
        IReadOnlyDictionary<string, FxSensitivityPosition> positions,
        IReadOnlyDictionary<string, decimal> shocks,
        decimal grossMarginBase)
    {
        ArgumentNullException.ThrowIfNull(positions);
        ArgumentNullException.ThrowIfNull(shocks);
        var rows = new SortedDictionary<string, SensitivityCurrencyDto>(StringComparer.Ordinal);
        var totals = new SensitivityTotalsDto();
        foreach (var (currency, position) in positions)
        {
            var shock = shocks.GetValueOrDefault(currency) / Percent;
            var rate = position.ToReportingRate;
            var unhedged = position.NetExposure * rate * shock;
            var hedged = (position.NetExposure + position.ForwardPosition) * rate * shock;
            var marginUnhedged = position.OperatingMargin * rate * shock;
            var coverage = Math.Clamp(position.HedgeRatio ?? 0m, 0m, Percent);
            var marginHedged = marginUnhedged * (1m - (coverage / Percent));
            var row = new SensitivityCurrencyDto
            {
                ShockPercent = Math.Round(shock * Percent, 2, MidpointRounding.AwayFromZero),
                UnhedgedPnl = FxFormat.Money(unhedged),
                HedgedPnl = FxFormat.Money(hedged),
                HedgeEffect = FxFormat.Money(hedged - unhedged),
                MarginImpactUnhedged = FxFormat.Money(marginUnhedged),
                MarginImpactHedged = FxFormat.Money(marginHedged),
            };
            rows[currency] = row;
            totals = totals with
            {
                UnhedgedPnl = FxFormat.Money(totals.UnhedgedPnl + row.UnhedgedPnl),
                HedgedPnl = FxFormat.Money(totals.HedgedPnl + row.HedgedPnl),
                HedgeEffect = FxFormat.Money(totals.HedgeEffect + row.HedgeEffect),
                MarginImpactUnhedged = FxFormat.Money(totals.MarginImpactUnhedged + row.MarginImpactUnhedged),
                MarginImpactHedged = FxFormat.Money(totals.MarginImpactHedged + row.MarginImpactHedged),
            };
        }

        totals = totals with
        {
            GrossMarginBase = FxFormat.Money(grossMarginBase),
            MarginPercentUnhedged = grossMarginBase == 0m ? null : Math.Round(totals.MarginImpactUnhedged / grossMarginBase * Percent, 2, MidpointRounding.AwayFromZero),
            MarginPercentHedged = grossMarginBase == 0m ? null : Math.Round(totals.MarginImpactHedged / grossMarginBase * Percent, 2, MidpointRounding.AwayFromZero),
            VarianceHedgedVsUnhedged = FxFormat.Money(totals.MarginImpactHedged - totals.MarginImpactUnhedged),
        };
        return (rows, totals);
    }
}
