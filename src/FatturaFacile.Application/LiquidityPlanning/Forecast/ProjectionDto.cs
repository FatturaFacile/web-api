// <copyright file="ProjectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>A rolling cash projection: the daily and the weekly series.</summary>
public sealed record ProjectionDto
{
    /// <summary>Gets the daily series.</summary>
    public IReadOnlyList<DailyPointDto> Daily { get; init; } = [];

    /// <summary>Gets the weekly series.</summary>
    public IReadOnlyList<WeeklyPointDto> Weekly { get; init; } = [];

    /// <summary>Gets the first negative day, or null when the balance stays positive.</summary>
    public NegativeBalanceDto? NegativeBalance { get; init; }
}
