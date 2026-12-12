// <copyright file="CashForecastDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// A stored cash forecast with its lines.
/// </summary>
/// <param name="Id">The forecast.</param>
/// <param name="ForecastNumber">The number.</param>
/// <param name="CalculationDate">The day the forecast starts on.</param>
/// <param name="HorizonDays">The days the forecast covers.</param>
/// <param name="OpeningCashBalance">The cash of the bank accounts on the calculation date.</param>
/// <param name="ProjectedInflows">The weighted inflows of the lines.</param>
/// <param name="ProjectedOutflows">The weighted outflows of the lines.</param>
/// <param name="ClosingCashBalance">The cash at the end of the horizon.</param>
/// <param name="MinLiquidityThreshold">The minimum liquidity.</param>
/// <param name="DeficitDetected">Whether the closing cash is below the minimum liquidity.</param>
/// <param name="DeficitDate">The first day the running cash falls below the minimum liquidity, if any.</param>
/// <param name="CreatedAt">The moment the forecast was generated.</param>
/// <param name="Lines">The expected flows, by day.</param>
public sealed record CashForecastDetailDto(
    Guid Id,
    string ForecastNumber,
    DateOnly CalculationDate,
    int HorizonDays,
    decimal OpeningCashBalance,
    decimal ProjectedInflows,
    decimal ProjectedOutflows,
    decimal ClosingCashBalance,
    decimal MinLiquidityThreshold,
    bool DeficitDetected,
    DateOnly? DeficitDate,
    DateTime? CreatedAt,
    IReadOnlyList<CashForecastLineDto> Lines);
