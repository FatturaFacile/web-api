// <copyright file="ConfidenceBandsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Forecasting;

/// <summary>The chart series of a stored run.</summary>
public sealed record ConfidenceBandsDto
{
    /// <summary>Gets the run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets when it was computed.</summary>
    public DateTime GeneratedAt { get; init; }

    /// <summary>Gets the days projected.</summary>
    public int HorizonDays { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the cash on the first day.</summary>
    public decimal StartingCashBalance { get; init; }

    /// <summary>Gets the days.</summary>
    public IReadOnlyList<string> Dates { get; init; } = [];

    /// <summary>Gets the pessimistic balances.</summary>
    public IReadOnlyList<decimal> P10 { get; init; } = [];

    /// <summary>Gets the expected balances.</summary>
    public IReadOnlyList<decimal> P50 { get; init; } = [];

    /// <summary>Gets the optimistic balances.</summary>
    public IReadOnlyList<decimal> P90 { get; init; } = [];

    /// <summary>Gets the statutory events of the horizon.</summary>
    [JsonPropertyName("statutoryEvents")]
    public IReadOnlyList<StatutoryEventDto> StatutoryEvents { get; init; } = [];

    /// <summary>Gets the key drivers.</summary>
    [JsonPropertyName("keyDrivers")]
    public KeyDriversDto KeyDrivers { get; init; } = new();

    /// <summary>Gets the what-if overrides, if any.</summary>
    [JsonPropertyName("whatIf")]
    public WhatIfDto? WhatIf { get; init; }

    /// <summary>Gets the lowest expected balance.</summary>
    public CashTroughDto? Trough { get; init; }
}
