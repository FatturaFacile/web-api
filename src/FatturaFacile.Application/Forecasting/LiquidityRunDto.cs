// <copyright file="LiquidityRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>A liquidity run as the simulation returns it.</summary>
public sealed record LiquidityRunDto
{
    /// <summary>Gets the identifier; a preview has one too, although it is not stored.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets when it was computed.</summary>
    public DateTime GeneratedAt { get; init; }

    /// <summary>Gets the days projected.</summary>
    public int HorizonDays { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the cash on the first day.</summary>
    public decimal StartingCashBalance { get; init; }

    /// <summary>Gets the lowest expected balance.</summary>
    public CashTroughDto? Trough { get; init; }

    /// <summary>Gets the daily buckets.</summary>
    public IReadOnlyList<DailyProjectionDto> DailyProjections { get; init; } = [];

    /// <summary>Gets the key drivers.</summary>
    public KeyDriversDto KeyDrivers { get; init; } = new();

    /// <summary>Gets the what-if overrides, if any.</summary>
    public WhatIfDto? WhatIfParameters { get; init; }
}
