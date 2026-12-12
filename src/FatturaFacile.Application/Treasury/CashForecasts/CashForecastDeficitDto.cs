// <copyright file="CashForecastDeficitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// The result of the evaluation of the funding deficit of a cash forecast.
/// </summary>
/// <param name="ForecastId">The forecast.</param>
/// <param name="OpeningBalance">The cash on the calculation date.</param>
/// <param name="Inflows">The weighted inflows of the lines.</param>
/// <param name="Outflows">The weighted outflows of the lines.</param>
/// <param name="ClosingBalance">The cash at the end of the horizon.</param>
/// <param name="DeficitDetected">Whether the closing cash is below the minimum liquidity.</param>
/// <param name="DeficitDate">The first day the running cash falls below the minimum liquidity, if any.</param>
public sealed record CashForecastDeficitDto(
    Guid ForecastId,
    decimal OpeningBalance,
    decimal Inflows,
    decimal Outflows,
    decimal ClosingBalance,
    bool DeficitDetected,
    DateOnly? DeficitDate);
