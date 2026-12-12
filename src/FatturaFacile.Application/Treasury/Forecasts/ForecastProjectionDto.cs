// <copyright file="ForecastProjectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// The daily projection of the cash under one scenario.
/// </summary>
/// <param name="Scenario">The code of the scenario.</param>
/// <param name="Name">The name of the scenario.</param>
/// <param name="Assumptions">The assumptions applied.</param>
/// <param name="TotalInflows">The money coming in over the horizon.</param>
/// <param name="TotalOutflows">The money going out over the horizon.</param>
/// <param name="ClosingBalance">The cash at the end of the horizon.</param>
/// <param name="LowestBalance">The day the cash is the lowest.</param>
/// <param name="FirstDayBelowMinimum">The first day the cash is under the minimum balance, if a minimum was sent and it is.</param>
/// <param name="NetBySource">The net flow of each source: receivable, payable, recurring.</param>
/// <param name="Days">The days with a flow, in order.</param>
public sealed record ForecastProjectionDto(
    string Scenario,
    string Name,
    ForecastAssumptionsDto Assumptions,
    decimal TotalInflows,
    decimal TotalOutflows,
    decimal ClosingBalance,
    ForecastLowestBalanceDto LowestBalance,
    DateOnly? FirstDayBelowMinimum,
    IReadOnlyDictionary<string, decimal> NetBySource,
    IReadOnlyList<ForecastDayDto> Days);
