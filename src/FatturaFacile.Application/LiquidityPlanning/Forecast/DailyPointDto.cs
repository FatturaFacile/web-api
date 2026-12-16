// <copyright file="DailyPointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>One day of the rolling cash projection.</summary>
public sealed record DailyPointDto
{
    /// <summary>Gets the day (yyyy-MM-dd).</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the inflows of the day.</summary>
    public string Inflows { get; init; } = string.Empty;

    /// <summary>Gets the outflows of the day.</summary>
    public string Outflows { get; init; } = string.Empty;

    /// <summary>Gets the net flow of the day.</summary>
    public string Net { get; init; } = string.Empty;

    /// <summary>Gets the closing balance of the day.</summary>
    public string Closing { get; init; } = string.Empty;

    /// <summary>Gets the flows by reliability tier.</summary>
    public IReadOnlyDictionary<string, TierAmountsDto> Tiers { get; init; } = new Dictionary<string, TierAmountsDto>(StringComparer.Ordinal);
}
