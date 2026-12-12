// <copyright file="CashForecastGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// The columns the cash forecast grid can sort, filter and list the values of.
/// </summary>
public static class CashForecastGridColumns
{
    /// <summary>The risk state of a forecast in deficit.</summary>
    public const string DeficitState = "deficit";

    /// <summary>The risk state of a forecast that covers the minimum liquidity.</summary>
    public const string CoveredState = "covered";

    /// <summary>Gets the columns of the forecasts, with the calculated "risk_state".</summary>
    public static GridColumnMap<CashForecast> Forecasts { get; } = new GridColumnMap<CashForecast>()
        .Add("id", f => f.Id)
        .Add("forecast_number", f => f.ForecastNumber)
        .Add("calculation_date", f => f.CalculationDate)
        .Add("horizon_days", f => f.HorizonDays)
        .Add("opening_cash_balance", f => f.OpeningCashBalance)
        .Add("projected_inflows", f => f.ProjectedInflows)
        .Add("projected_outflows", f => f.ProjectedOutflows)
        .Add("closing_cash_balance", f => f.ClosingCashBalance)
        .Add("min_liquidity_threshold", f => f.MinLiquidityThreshold)
        .Add("deficit_detected", f => f.DeficitDetected)
        .Add("deficit_date", f => f.DeficitDate)
        .Add("risk_state", f => f.DeficitDetected ? DeficitState : CoveredState)
        .Add("created_at", f => f.CreatedAt);
}
