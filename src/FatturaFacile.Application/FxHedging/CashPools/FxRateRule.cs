// <copyright file="FxRateRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Application.FxHedging.Common;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>
/// The rule of an intercompany interest rate: reference rate plus spread in basis points, never below the optional floor (Laravel "RateRuleCalculator").
/// It is stored as JSON in the pool.
/// </summary>
public sealed record FxRateRule
{
    private const decimal BasisPointsPerPercent = 100m;
    private const string DefaultReference = "FIXED";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>Gets the name of the reference rate.</summary>
    [JsonPropertyName("reference_rate")]
    public string ReferenceRate { get; init; } = DefaultReference;

    /// <summary>Gets the reference rate, in percent.</summary>
    [JsonPropertyName("reference_rate_percent")]
    public decimal ReferenceRatePercent { get; init; }

    /// <summary>Gets the spread, in basis points.</summary>
    [JsonPropertyName("spread_bps")]
    public int SpreadBps { get; init; }

    /// <summary>Gets the lowest rate, in percent.</summary>
    [JsonPropertyName("floor_percent")]
    public decimal? FloorPercent { get; init; }

    /// <summary>Reads a rule from its JSON; an empty or unreadable text is the default rule (fixed, zero).</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The rule.</returns>
    public static FxRateRule Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new FxRateRule();
        }

        try
        {
            return JsonSerializer.Deserialize<FxRateRule>(json, JsonOptions) ?? new FxRateRule();
        }
        catch (JsonException)
        {
            return new FxRateRule();
        }
    }

    /// <summary>Writes the rule as JSON.</summary>
    /// <returns>The JSON.</returns>
    public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);

    /// <summary>Gets the effective annual rate: the reference plus the spread, never below the floor, rounded to four decimals.</summary>
    /// <returns>The rate, in percent.</returns>
    public decimal Effective()
    {
        var rate = ReferenceRatePercent + (SpreadBps / BasisPointsPerPercent);
        if (FloorPercent is { } floor && floor > rate)
        {
            rate = floor;
        }

        return FxFormat.Round(rate, FxFormat.PercentDecimals);
    }
}
