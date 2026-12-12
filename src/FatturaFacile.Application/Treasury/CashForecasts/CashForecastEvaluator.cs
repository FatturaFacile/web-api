// <copyright file="CashForecastEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// Evaluates the funding deficit of a cash forecast (Laravel "CashForecastService::evaluateDeficits"): the weighted inflows and outflows
/// of the lines are added to the opening cash, the forecast is in deficit when the closing cash is below the minimum liquidity, and the
/// deficit date is the first line, by day, after which the running cash is below it.
/// </summary>
public static class CashForecastEvaluator
{
    /// <summary>
    /// Evaluates a forecast against its lines and stores the result on it.
    /// </summary>
    /// <param name="forecast">The forecast.</param>
    /// <param name="lines">The lines of the forecast.</param>
    public static void Evaluate(CashForecast forecast, IReadOnlyList<CashForecastLine> lines)
    {
        ArgumentNullException.ThrowIfNull(forecast);
        ArgumentNullException.ThrowIfNull(lines);
        var inflows = lines.Where(IsInflow).Sum(l => l.WeightedAmount);
        var outflows = lines.Where(l => !IsInflow(l)).Sum(l => l.WeightedAmount);
        var closing = forecast.OpeningCashBalance + inflows - outflows;
        var deficit = closing < forecast.MinLiquidityThreshold;
        DateOnly? deficitDate = null;
        if (deficit)
        {
            var running = forecast.OpeningCashBalance;
            foreach (var line in lines.OrderBy(l => l.ProjectedDate).ThenByDescending(IsInflow).ThenBy(l => l.Id))
            {
                running += IsInflow(line) ? line.WeightedAmount : -line.WeightedAmount;
                if (running < forecast.MinLiquidityThreshold)
                {
                    deficitDate = line.ProjectedDate;
                    break;
                }
            }
        }

        forecast.ApplyEvaluation(inflows, outflows, closing, deficit, deficitDate);
    }

    private static bool IsInflow(CashForecastLine line) => string.Equals(line.FlowType, ForecastFlowTypes.Inflow, StringComparison.Ordinal);
}
