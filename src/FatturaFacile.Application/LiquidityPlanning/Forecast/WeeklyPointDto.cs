// <copyright file="WeeklyPointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>One week of the rolling cash projection.</summary>
public sealed record WeeklyPointDto
{
    /// <summary>Gets the first day of the week.</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the last day of the week.</summary>
    public string WeekEnd { get; init; } = string.Empty;

    /// <summary>Gets the inflows of the week.</summary>
    public string Inflows { get; init; } = string.Empty;

    /// <summary>Gets the outflows of the week.</summary>
    public string Outflows { get; init; } = string.Empty;

    /// <summary>Gets the net flow of the week.</summary>
    public string Net { get; init; } = string.Empty;

    /// <summary>Gets the closing balance of the week.</summary>
    public string Closing { get; init; } = string.Empty;

    /// <summary>Gets the flows by reliability tier.</summary>
    public IReadOnlyDictionary<string, TierAmountsDto> Tiers { get; init; } = new Dictionary<string, TierAmountsDto>(StringComparer.Ordinal);
}
