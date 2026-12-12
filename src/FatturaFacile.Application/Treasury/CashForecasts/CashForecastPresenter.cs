// <copyright file="CashForecastPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// Turns a cash forecast and its lines into their representations.
/// </summary>
public static class CashForecastPresenter
{
    /// <summary>Presents a forecast.</summary>
    /// <param name="forecast">The forecast.</param>
    /// <returns>The forecast, as the API shows it.</returns>
    public static CashForecastDto Present(CashForecast forecast)
    {
        ArgumentNullException.ThrowIfNull(forecast);
        return new CashForecastDto(
            forecast.Id,
            forecast.ForecastNumber,
            forecast.CalculationDate,
            forecast.HorizonDays,
            forecast.OpeningCashBalance,
            forecast.ProjectedInflows,
            forecast.ProjectedOutflows,
            forecast.ClosingCashBalance,
            forecast.MinLiquidityThreshold,
            forecast.DeficitDetected,
            forecast.DeficitDate,
            forecast.CreatedAt);
    }

    /// <summary>Presents a forecast with its lines.</summary>
    /// <param name="forecast">The forecast.</param>
    /// <param name="lines">The lines, in order.</param>
    /// <returns>The forecast, as the API shows it.</returns>
    public static CashForecastDetailDto Present(CashForecast forecast, IReadOnlyList<CashForecastLine> lines)
    {
        ArgumentNullException.ThrowIfNull(forecast);
        ArgumentNullException.ThrowIfNull(lines);
        return new CashForecastDetailDto(
            forecast.Id,
            forecast.ForecastNumber,
            forecast.CalculationDate,
            forecast.HorizonDays,
            forecast.OpeningCashBalance,
            forecast.ProjectedInflows,
            forecast.ProjectedOutflows,
            forecast.ClosingCashBalance,
            forecast.MinLiquidityThreshold,
            forecast.DeficitDetected,
            forecast.DeficitDate,
            forecast.CreatedAt,
            [.. lines.Select(Present)]);
    }

    /// <summary>Presents a line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The line, as the API shows it.</returns>
    public static CashForecastLineDto Present(CashForecastLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new CashForecastLineDto(
            line.Id,
            line.ProjectedDate,
            line.SourceCategory,
            line.FlowType,
            line.ConfidenceWeight,
            line.ExpectedAmount,
            line.WeightedAmount,
            line.Currency,
            line.SourceReference,
            line.SourceEntityId);
    }

    /// <summary>Presents the evaluation of a forecast.</summary>
    /// <param name="forecast">The forecast, evaluated.</param>
    /// <returns>The evaluation, as the API shows it.</returns>
    public static CashForecastDeficitDto PresentDeficit(CashForecast forecast)
    {
        ArgumentNullException.ThrowIfNull(forecast);
        return new CashForecastDeficitDto(
            forecast.Id,
            forecast.OpeningCashBalance,
            forecast.ProjectedInflows,
            forecast.ProjectedOutflows,
            forecast.ClosingCashBalance,
            forecast.DeficitDetected,
            forecast.DeficitDate);
    }
}
