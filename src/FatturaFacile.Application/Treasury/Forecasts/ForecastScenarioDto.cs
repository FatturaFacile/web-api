// <copyright file="ForecastScenarioDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// A liquidity forecast scenario and its assumptions, as the Laravel "ForecastScenarioResource" shows it.
/// </summary>
/// <param name="Id">The scenario.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description, if any.</param>
/// <param name="CollectionDelayDays">The days the collections are delayed by.</param>
/// <param name="DisbursementAccelerationDays">The days the payments are brought forward by.</param>
/// <param name="SalesGrowthFactor">The factor the expected inflows are multiplied by.</param>
/// <param name="IsActive">Whether the scenario is in use.</param>
public sealed record ForecastScenarioDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    int CollectionDelayDays,
    int DisbursementAccelerationDays,
    decimal SalesGrowthFactor,
    bool IsActive);
