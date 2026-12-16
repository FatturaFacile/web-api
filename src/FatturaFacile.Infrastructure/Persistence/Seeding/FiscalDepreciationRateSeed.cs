// <copyright file="FiscalDepreciationRateSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>One row of the embedded file "fiscal-depreciation-rates.json".</summary>
public sealed record FiscalDepreciationRateSeed
{
    /// <summary>Gets the jurisdiction, CH or IT.</summary>
    [JsonPropertyName("jurisdiction")]
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the regime code.</summary>
    [JsonPropertyName("regime_code")]
    public string RegimeCode { get; init; } = string.Empty;

    /// <summary>Gets the sector code.</summary>
    [JsonPropertyName("sector_code")]
    public string SectorCode { get; init; } = string.Empty;

    /// <summary>Gets the sector name.</summary>
    [JsonPropertyName("sector_name")]
    public string SectorName { get; init; } = string.Empty;

    /// <summary>Gets the category code.</summary>
    [JsonPropertyName("category_code")]
    public string CategoryCode { get; init; } = string.Empty;

    /// <summary>Gets the category name.</summary>
    [JsonPropertyName("category_name")]
    public string CategoryName { get; init; } = string.Empty;

    /// <summary>Gets the declining balance rate, a decimal string.</summary>
    [JsonPropertyName("declining_rate_percent")]
    public string? DecliningRatePercent { get; init; }

    /// <summary>Gets the straight line rate, a decimal string.</summary>
    [JsonPropertyName("linear_rate_percent")]
    public string? LinearRatePercent { get; init; }

    /// <summary>Gets a value indicating whether the first year takes half the rate.</summary>
    [JsonPropertyName("first_year_half_rate")]
    public bool FirstYearHalfRate { get; init; }

    /// <summary>Gets a value indicating whether the asset can be expensed at once.</summary>
    [JsonPropertyName("immediate_expensing_allowed")]
    public bool ImmediateExpensingAllowed { get; init; }

    /// <summary>Gets the threshold of the immediate expensing, a decimal string.</summary>
    [JsonPropertyName("immediate_expensing_threshold")]
    public string? ImmediateExpensingThreshold { get; init; }

    /// <summary>Gets the legal reference.</summary>
    [JsonPropertyName("legal_reference")]
    public string? LegalReference { get; init; }

    /// <summary>Gets the translations of the category name, keyed by locale.</summary>
    [JsonPropertyName("translations")]
    public JsonElement Translations { get; init; }
}
